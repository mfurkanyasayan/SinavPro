using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.Services;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class ExamController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly ExamAttemptRepository _attemptRepository;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public ExamController(ExamRepository examRepository, CategoryRepository categoryRepository,
            ExamAttemptRepository attemptRepository, AdminNotifier notifier, IMapper mapper, INotyfService notyf)
        {
            _examRepository = examRepository;
            _categoryRepository = categoryRepository;
            _attemptRepository = attemptRepository;
            _notifier = notifier;
            _mapper = mapper;
            _notyf = notyf;
        }

        private async Task FillCategoriesAsync()
        {
            var list = await _categoryRepository.GetAllAsync();
            ViewBag.CategoryList = list.OrderBy(c => c.Name).ToList();
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var exams = categoryId.HasValue
                ? await _examRepository.GetByCategoryIdAsync(categoryId.Value)
                : await _examRepository.GetAllWithDetailsAsync();

            await FillCategoriesAsync();
            ViewBag.SelectedCategoryId = categoryId;

            var model = _mapper.Map<List<ExamModel>>(exams.OrderByDescending(e => e.Created).ToList());
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? categoryId)
        {
            await FillCategoriesAsync();
            var model = new ExamModel();
            if (categoryId.HasValue) model.CategoryId = categoryId.Value;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExamModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                return View(model);
            }

            var exam = _mapper.Map<Exam>(model);
            exam.Id = 0;
            exam.IsActive = true;
            exam.Description = model.Description ?? string.Empty;
            exam.Created = DateTime.Now;
            exam.Updated = DateTime.Now;
            await _examRepository.AddAsync(exam);
            await _notifier.ExamChangedAsync("Yeni sınav oluşturuldu", $"\"{exam.Title}\" sınavı eklendi.");

            _notyf.Success("Sınav Eklendi. Şimdi sorularını ekleyebilirsiniz.");
            return RedirectToAction("Index", "Question", new { examId = exam.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var exam = await _examRepository.GetByIdWithDetailsAsync(id);
            if (exam == null)
            {
                _notyf.Error("Sınav bulunamadı.");
                return RedirectToAction("Index");
            }

            await FillCategoriesAsync();
            return View(_mapper.Map<ExamModel>(exam));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ExamModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                return View(model);
            }

            var exam = await _examRepository.GetByIdAsync(model.Id);
            if (exam == null)
            {
                _notyf.Error("Sınav bulunamadı.");
                return RedirectToAction("Index");
            }

            var wasPublished = exam.IsPublished;
            exam.Title = model.Title;
            exam.Description = model.Description ?? string.Empty;
            exam.DurationMinutes = model.DurationMinutes;
            exam.PassingScore = model.PassingScore;
            exam.Difficulty = model.Difficulty;
            exam.IsPublished = model.IsPublished;
            exam.CategoryId = model.CategoryId;
            exam.Updated = DateTime.Now;
            await _examRepository.UpdateAsync(exam);

            if (wasPublished != exam.IsPublished)
                await _notifier.ExamChangedAsync(exam.IsPublished ? "Sınav yayınlandı" : "Sınav taslağa alındı",
                    $"\"{exam.Title}\" {(exam.IsPublished ? "yayına alındı." : "pasife alındı.")}",
                    exam.IsPublished ? "fa-solid fa-rocket" : "fa-solid fa-pen", exam.IsPublished ? "#10b981" : "#64748b");

            _notyf.Success("Sınav Güncellendi.");
            return RedirectToAction("Index");
        }

        // AJAX: Tek tıkla Yayına Al / Pasife Al
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(int id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
                return Json(new { success = false, message = "Sınav bulunamadı." });

            if (!exam.IsPublished)
            {
                var questionCount = await _examRepository.Where(e => e.Id == id)
                    .Select(e => e.Questions.Count).FirstOrDefaultAsync();

                if (questionCount == 0)
                    return Json(new { success = false, isPublished = false, message = "Soru içermeyen sınav yayına alınamaz. Önce soru ekleyin." });
            }

            exam.IsPublished = !exam.IsPublished;
            await _examRepository.UpdateAsync(exam);

            await _notifier.ExamChangedAsync(exam.IsPublished ? "Sınav yayınlandı" : "Sınav taslağa alındı",
                $"\"{exam.Title}\" {(exam.IsPublished ? "yayına alındı." : "pasife alındı.")}",
                exam.IsPublished ? "fa-solid fa-rocket" : "fa-solid fa-pen", exam.IsPublished ? "#10b981" : "#64748b");

            return Json(new
            {
                success = true,
                isPublished = exam.IsPublished,
                message = exam.IsPublished
                    ? $"\"{exam.Title}\" yayına alındı."
                    : $"\"{exam.Title}\" pasife alındı."
            });
        }

        // Tek tıkla sınavı tüm soruları ile kopyala
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duplicate(int id)
        {
            var exam = await _examRepository.GetByIdWithDetailsAsync(id);
            if (exam == null)
            {
                _notyf.Error("Sınav bulunamadı.");
                return RedirectToAction("Index");
            }

            var now = DateTime.Now;
            var baseTitle = exam.Title.Length > 140 ? exam.Title.Substring(0, 140) : exam.Title;

            var copy = new Exam
            {
                Title = $"{baseTitle} - Kopya",
                Description = exam.Description,
                DurationMinutes = exam.DurationMinutes,
                PassingScore = exam.PassingScore,
                Difficulty = exam.Difficulty,
                IsPublished = false,
                CategoryId = exam.CategoryId,
                IsActive = true,
                Created = now,
                Updated = now,
                Questions = exam.Questions.Select(q => new Question
                {
                    Text = q.Text,
                    ImageUrl = q.ImageUrl,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    CorrectOption = q.CorrectOption,
                    Points = q.Points,
                    IsActive = q.IsActive,
                    Created = now,
                    Updated = now
                }).ToList()
            };

            await _examRepository.AddAsync(copy);
            await _notifier.ExamChangedAsync("Sınav kopyalandı", $"\"{copy.Title}\" ({copy.Questions.Count} soru) oluşturuldu.", "fa-regular fa-clone", "#6366f1");

            _notyf.Success($"Sınav {copy.Questions.Count} soru ile birlikte kopyalandı.");
            return RedirectToAction("Index");
        }

        // AJAX: Silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
                return Json(new { success = false, message = "Sınav bulunamadı." });

            var title = exam.Title;

            // Exam -> ExamAttempt ilişkisi Restrict: önce bu sınavın denemeleri (cevaplarıyla) silinir, sonra sınav.
            await _attemptRepository.DeleteByExamIdAsync(id);
            await _examRepository.DeleteAsync(id);

            await _notifier.ExamChangedAsync("Sınav silindi", $"\"{title}\" sınavı silindi.", "fa-solid fa-trash", "#ef4444");

            return Json(new { success = true, message = $"\"{title}\" sınavı silindi." });
        }
    }
}
