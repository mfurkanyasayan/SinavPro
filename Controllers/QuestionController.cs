using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class QuestionController : Controller
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxImageSize = 2 * 1024 * 1024; // 2 MB

        private readonly QuestionRepository _questionRepository;
        private readonly ExamRepository _examRepository;
        private readonly UserAnswerRepository _answerRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;

        public QuestionController(QuestionRepository questionRepository, ExamRepository examRepository,
            UserAnswerRepository answerRepository, IMapper mapper, INotyfService notyf, IWebHostEnvironment env)
        {
            _questionRepository = questionRepository;
            _examRepository = examRepository;
            _answerRepository = answerRepository;
            _mapper = mapper;
            _notyf = notyf;
            _env = env;
        }

        private async Task FillExamsAsync()
        {
            var list = await _examRepository.GetAllAsync();
            ViewBag.ExamList = list.OrderBy(e => e.Title).ToList();
        }

        private async Task<List<QuestionModel>> FilterAsync(string? q, int? examId)
        {
            var list = await _questionRepository.GetAllWithExamAsync();

            if (examId.HasValue && examId.Value > 0)
                list = list.Where(x => x.ExamId == examId.Value).ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                const StringComparison cmp = StringComparison.CurrentCultureIgnoreCase;
                list = list.Where(x =>
                    x.Text.Contains(term, cmp) ||
                    x.OptionA.Contains(term, cmp) || x.OptionB.Contains(term, cmp) ||
                    x.OptionC.Contains(term, cmp) || x.OptionD.Contains(term, cmp) ||
                    (x.Exam != null && x.Exam.Title.Contains(term, cmp))).ToList();
            }

            return _mapper.Map<List<QuestionModel>>(list);
        }

        public async Task<IActionResult> Index(int? examId)
        {
            await FillExamsAsync();
            ViewBag.SelectedExamId = examId;
            return View(await FilterAsync(null, examId));
        }

        // AJAX: canlı arama / filtreleme (tablo gövdesini döndürür)
        [HttpGet]
        public async Task<IActionResult> Search(string? q, int? examId)
        {
            var list = await FilterAsync(q, examId);
            Response.Headers["X-Total-Count"] = list.Count.ToString();
            return PartialView("_QuestionRows", list);
        }

        // AJAX: hızlı soru önizleme modalı
        [HttpGet]
        public async Task<IActionResult> Preview(int id)
        {
            var question = await _questionRepository.GetByIdWithExamAsync(id);
            if (question == null) return NotFound();

            return PartialView("_QuestionPreview", _mapper.Map<QuestionModel>(question));
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? examId)
        {
            await FillExamsAsync();
            var model = new QuestionModel();
            if (examId.HasValue) model.ExamId = examId.Value;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuestionModel model)
        {
            ValidateImage(model.ImageFile);

            if (!ModelState.IsValid)
            {
                await FillExamsAsync();
                return View(model);
            }

            var question = _mapper.Map<Question>(model);
            question.Id = 0;
            question.IsActive = true;
            question.ImageUrl = model.ImageFile != null ? await SaveImageAsync(model.ImageFile) : null;
            question.Created = DateTime.Now;
            question.Updated = DateTime.Now;
            await _questionRepository.AddAsync(question);

            _notyf.Success("Soru Eklendi.");
            return RedirectToAction("Index", new { examId = question.ExamId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var question = await _questionRepository.GetByIdWithExamAsync(id);
            if (question == null)
            {
                _notyf.Error("Soru bulunamadı.");
                return RedirectToAction("Index");
            }

            await FillExamsAsync();
            return View(_mapper.Map<QuestionModel>(question));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(QuestionModel model)
        {
            ValidateImage(model.ImageFile);

            if (!ModelState.IsValid)
            {
                await FillExamsAsync();
                return View(model);
            }

            var question = await _questionRepository.GetByIdAsync(model.Id);
            if (question == null)
            {
                _notyf.Error("Soru bulunamadı.");
                return RedirectToAction("Index");
            }

            question.Text = model.Text;
            question.OptionA = model.OptionA;
            question.OptionB = model.OptionB;
            question.OptionC = model.OptionC;
            question.OptionD = model.OptionD;
            question.CorrectOption = model.CorrectOption;
            question.Points = model.Points;
            question.ExamId = model.ExamId;

            var removeImage = Request.Form.ContainsKey("RemoveImage");
            if (model.ImageFile != null)
            {
                await DeleteImageIfUnusedAsync(question.ImageUrl, question.Id);
                question.ImageUrl = await SaveImageAsync(model.ImageFile);
            }
            else if (removeImage)
            {
                await DeleteImageIfUnusedAsync(question.ImageUrl, question.Id);
                question.ImageUrl = null;
            }

            question.Updated = DateTime.Now;
            await _questionRepository.UpdateAsync(question);

            _notyf.Success("Soru Güncellendi.");
            return RedirectToAction("Index", new { examId = question.ExamId });
        }

        // AJAX: Silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                return Json(new { success = false, message = "Soru bulunamadı." });

            var imageUrl = question.ImageUrl;

            // Question -> UserAnswer ilişkisi NoAction: önce bu soruya verilmiş cevaplar temizlenir (FK hatası olmaz)
            await _answerRepository.DeleteByQuestionIdAsync(id);
            await _questionRepository.DeleteAsync(id);
            await DeleteImageIfUnusedAsync(imageUrl, id);

            return Json(new { success = true, message = "Soru silindi." });
        }

        // ---------- Yardımcılar ----------
        private void ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError("ImageFile", "Sadece JPG, PNG, GIF veya WEBP dosyaları yüklenebilir.");

            if (file.Length > MaxImageSize)
                ModelState.AddModelError("ImageFile", "Görsel boyutu en fazla 2 MB olabilir.");
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "uploads", "questions");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
            var fullPath = Path.Combine(folder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return "/uploads/questions/" + fileName;
        }

        // Kopyalanan sınavlarda aynı görsel birden fazla soruda kullanılabilir
        private async Task DeleteImageIfUnusedAsync(string? imageUrl, int exceptQuestionId)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            var stillUsed = await _questionRepository
                .Where(q => q.ImageUrl == imageUrl && q.Id != exceptQuestionId)
                .AnyAsync();
            if (stillUsed) return;

            var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}
