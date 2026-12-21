using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.Services;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    /// <summary>Sınav detayı, çözme, sunucu taraflı puanlama ve sonuç ekranı.</summary>
    public class QuizController : Controller
    {
        private const int SubmitGraceSeconds = 20;   // ağ gecikmesi toleransı
        private static readonly string[] ValidOptions = { "A", "B", "C", "D" };

        private readonly ExamRepository _examRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly ExamAttemptRepository _attemptRepository;
        private readonly UserAnswerRepository _answerRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public QuizController(ExamRepository examRepository, QuestionRepository questionRepository,
            ExamAttemptRepository attemptRepository, UserAnswerRepository answerRepository,
            UserManager<AppUser> userManager, AdminNotifier notifier, IMapper mapper, INotyfService notyf)
        {
            _examRepository = examRepository;
            _questionRepository = questionRepository;
            _attemptRepository = attemptRepository;
            _answerRepository = answerRepository;
            _userManager = userManager;
            _notifier = notifier;
            _mapper = mapper;
            _notyf = notyf;
        }

        // ---------- SINAV DETAY ----------
        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            var exam = await _examRepository.GetPublishedByIdWithQuestionsAsync(id);
            if (exam == null || exam.Questions.Count == 0)
            {
                _notyf.Error("Sınav bulunamadı veya yayında değil.");
                return RedirectToAction("Index", "Home");
            }

            var model = new QuizDetailModel
            {
                Exam = _mapper.Map<ExamModel>(exam),
                TotalPoints = exam.Questions.Sum(q => q.Points)
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User)!;
                var mine = (await _attemptRepository.GetByUserIdAsync(userId)).Where(a => a.ExamId == id).ToList();
                var completed = mine.Where(a => a.IsCompleted).ToList();

                model.AttemptCount = completed.Count;
                if (completed.Count > 0)
                {
                    var best = completed.OrderByDescending(a => a.Score).First();
                    model.BestScore = best.Score;
                    model.BestPassed = best.IsPassed;
                }

                var open = mine.FirstOrDefault(a => !a.IsCompleted && a.ExpiresAt > DateTime.Now);
                model.InProgressAttemptId = open?.Id;
                model.RecentAttempts = _mapper.Map<List<AttemptHistoryModel>>(completed.Take(5).ToList());
            }

            return View(model);
        }

        // ---------- SINAVA BAŞLA ----------
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(int id)
        {
            var exam = await _examRepository.GetPublishedByIdWithQuestionsAsync(id);
            if (exam == null || exam.Questions.Count == 0)
            {
                _notyf.Error("Sınav bulunamadı veya yayında değil.");
                return RedirectToAction("Index", "Home");
            }

            var userId = _userManager.GetUserId(User)!;

            var existing = await _attemptRepository.GetInProgressAsync(userId, id);
            if (existing != null)
            {
                if (existing.ExpiresAt > DateTime.Now)
                    return RedirectToAction(nameof(Take), new { id = existing.Id });

                // Süresi dolmuş eski deneme: kayıtlı cevaplarla kapat, yenisini aç
                await FinishAttemptAsync(existing, exam, null);
            }

            var now = DateTime.Now;
            var attempt = new ExamAttempt
            {
                UserId = userId,
                ExamId = exam.Id,
                StartedAt = now,
                ExpiresAt = now.AddMinutes(exam.DurationMinutes),
                TotalPoints = exam.Questions.Sum(q => q.Points),
                IsActive = true,
                Created = now,
                Updated = now
            };
            await _attemptRepository.AddAsync(attempt);

            return RedirectToAction(nameof(Take), new { id = attempt.Id });
        }

        // ---------- SINAV ÇÖZME ----------
        [Authorize]
        public async Task<IActionResult> Take(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var attempt = await _attemptRepository.GetByIdWithDetailsAsync(id);

            if (attempt == null || attempt.UserId != userId)
                return NotFound();

            if (attempt.IsCompleted)
                return RedirectToAction(nameof(Result), new { id });

            var exam = await _examRepository.GetByIdWithDetailsAsync(attempt.ExamId);
            if (exam == null) return NotFound();

            // Süre bittiyse sunucu kapatır
            if (attempt.ExpiresAt <= DateTime.Now)
            {
                await FinishAttemptAsync(attempt, exam, null);
                _notyf.Warning("Süreniz dolduğu için sınav otomatik olarak sonlandırıldı.");
                return RedirectToAction(nameof(Result), new { id });
            }

            var questions = exam.Questions.Where(q => q.IsActive).OrderBy(q => q.Id).ToList();
            var saved = attempt.Answers.ToDictionary(a => a.QuestionId, a => a.SelectedOption);

            // ExamQuestionModel içinde CorrectOption YOKTUR -> doğru cevap istemciye gitmez
            var qModels = _mapper.Map<List<ExamQuestionModel>>(questions);
            for (var i = 0; i < qModels.Count; i++)
            {
                qModels[i].Order = i + 1;
                qModels[i].SelectedOption = saved.TryGetValue(qModels[i].QuestionId, out var s) ? s : null;
            }

            var model = new ExamTakeModel
            {
                AttemptId = attempt.Id,
                ExamId = exam.Id,
                Title = exam.Title,
                Description = exam.Description,
                CategoryName = exam.Category?.Name ?? string.Empty,
                CategoryColor = exam.Category?.ColorCode ?? "#4e73df",
                DurationMinutes = exam.DurationMinutes,
                RemainingSeconds = Math.Max(1, (int)(attempt.ExpiresAt - DateTime.Now).TotalSeconds),
                Questions = qModels
            };
            return View(model);
        }

        // AJAX: her cevap seçiminde otomatik kaydet (sayfa yenilenirse cevaplar kaybolmaz)
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAnswer(int attemptId, int questionId, string? option)
        {
            var userId = _userManager.GetUserId(User)!;
            var attempt = await _attemptRepository.Where(a => a.Id == attemptId && a.UserId == userId).FirstOrDefaultAsync();

            if (attempt == null || attempt.IsCompleted || DateTime.Now > attempt.ExpiresAt.AddSeconds(SubmitGraceSeconds))
                return Json(new { success = false });

            if (!await _questionRepository.Where(q => q.Id == questionId && q.ExamId == attempt.ExamId).AnyAsync())
                return Json(new { success = false });

            var selected = NormalizeOption(option);
            var answer = await _answerRepository.Where(a => a.ExamAttemptId == attemptId && a.QuestionId == questionId).FirstOrDefaultAsync();

            if (answer == null)
            {
                await _answerRepository.AddAsync(new UserAnswer
                {
                    ExamAttemptId = attemptId,
                    QuestionId = questionId,
                    SelectedOption = selected,
                    IsActive = true
                });
            }
            else
            {
                answer.SelectedOption = selected;
                answer.Updated = DateTime.Now;
                await _answerRepository.SaveAsync();
            }

            return Json(new { success = true });
        }

        // ---------- SINAVI BİTİR (puanlama SUNUCUDA yapılır) ----------
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ExamSubmitModel model)
        {
            var userId = _userManager.GetUserId(User)!;
            var attempt = await _attemptRepository.GetByIdWithDetailsAsync(model.AttemptId);

            if (attempt == null || attempt.UserId != userId)
                return NotFound();

            if (attempt.IsCompleted)
                return RedirectToAction(nameof(Result), new { id = attempt.Id });

            var exam = await _examRepository.GetByIdWithDetailsAsync(attempt.ExamId);
            if (exam == null) return NotFound();

            // Süre + tolerans aşıldıysa gönderilen cevaplar YOK sayılır, yalnızca süre içinde kaydedilenler puanlanır
            var late = DateTime.Now > attempt.ExpiresAt.AddSeconds(SubmitGraceSeconds);
            await FinishAttemptAsync(attempt, exam, late ? null : model.Answers);

            if (late) _notyf.Warning("Süre dolduktan sonra gönderilen cevaplar değerlendirilmedi.");

            var user = await _userManager.GetUserAsync(User);
            await _notifier.ExamCompletedAsync(attempt, user?.FullName ?? user?.UserName ?? "Kullanıcı", exam.Title);

            return RedirectToAction(nameof(Result), new { id = attempt.Id });
        }

        // ---------- SONUÇ ----------
        [Authorize]
        public async Task<IActionResult> Result(int id)
        {
            var attempt = await _attemptRepository.GetByIdWithDetailsAsync(id);
            if (attempt == null) return NotFound();

            var isAdmin = User.IsInRole(RoleNames.Admin);
            var userId = _userManager.GetUserId(User);

            // Kullanıcı yalnızca kendi sonucunu görür, Admin hepsini
            if (!isAdmin && attempt.UserId != userId)
                return Forbid();

            if (!attempt.IsCompleted)
            {
                if (attempt.UserId != userId)
                {
                    _notyf.Information("Bu sınav henüz tamamlanmadı.");
                    return RedirectToAction("Results", "Admin");
                }

                if (attempt.ExpiresAt > DateTime.Now)
                    return RedirectToAction(nameof(Take), new { id });

                var exam = await _examRepository.GetByIdWithDetailsAsync(attempt.ExamId);
                if (exam == null) return NotFound();
                await FinishAttemptAsync(attempt, exam, null);
            }

            var model = _mapper.Map<ExamResultModel>(attempt);
            model.Answers = model.Answers.OrderBy(a => a.QuestionId).ToList();
            for (var i = 0; i < model.Answers.Count; i++) model.Answers[i].Order = i + 1;

            ViewBag.IsOwner = attempt.UserId == userId;
            return View(model);
        }

        // ---------- Yardımcılar ----------
        private static string? NormalizeOption(string? option)
        {
            var o = option?.Trim().ToUpperInvariant();
            return o != null && ValidOptions.Contains(o) ? o : null;
        }

        /// <summary>Denemeyi puanlar ve kapatır. submitted == null ise önceden kaydedilmiş cevaplar kullanılır.</summary>
        private async Task FinishAttemptAsync(ExamAttempt attempt, Exam exam, IEnumerable<AnswerItemModel>? submitted)
        {
            var questions = exam.Questions.Where(q => q.IsActive).ToList();
            var saved = attempt.Answers.GroupBy(a => a.QuestionId).ToDictionary(g => g.Key, g => g.First());
            var submittedMap = submitted?
                .GroupBy(x => x.QuestionId)
                .ToDictionary(g => g.Key, g => NormalizeOption(g.First().SelectedOption));

            int correct = 0, wrong = 0, empty = 0, earned = 0, total = 0;
            var now = DateTime.Now;
            var newAnswers = new List<UserAnswer>();

            foreach (var q in questions)
            {
                string? selected;
                if (submittedMap != null && submittedMap.TryGetValue(q.Id, out var fromForm))
                    selected = fromForm;
                else
                    selected = saved.TryGetValue(q.Id, out var old) ? old.SelectedOption : null;

                var isCorrect = selected != null && selected == q.CorrectOption;
                var points = isCorrect ? q.Points : 0;

                if (selected == null) empty++;
                else if (isCorrect) correct++;
                else wrong++;

                earned += points;
                total += q.Points;

                if (saved.TryGetValue(q.Id, out var existing))
                {
                    existing.SelectedOption = selected;
                    existing.IsCorrect = isCorrect;
                    existing.EarnedPoints = points;
                    existing.Updated = now;
                }
                else
                {
                    newAnswers.Add(new UserAnswer
                    {
                        ExamAttemptId = attempt.Id,
                        QuestionId = q.Id,
                        SelectedOption = selected,
                        IsCorrect = isCorrect,
                        EarnedPoints = points,
                        IsActive = true,
                        Created = now,
                        Updated = now
                    });
                }
            }

            attempt.TotalPoints = total;
            attempt.EarnedPoints = earned;
            attempt.CorrectCount = correct;
            attempt.WrongCount = wrong;
            attempt.EmptyCount = empty;
            attempt.Score = total == 0 ? 0 : (int)Math.Round(earned * 100.0 / total, MidpointRounding.AwayFromZero);
            attempt.IsPassed = attempt.Score >= exam.PassingScore;
            attempt.IsCompleted = true;
            attempt.FinishedAt = now > attempt.ExpiresAt ? attempt.ExpiresAt : now;   // süre aşımı harcanan süreye yazılmaz
            attempt.Updated = now;

            // Yeni cevaplar eklenir ve tüm değişiklikler tek SaveChanges ile kaydedilir
            await _answerRepository.AddRangeAsync(newAnswers);
        }
    }
}
