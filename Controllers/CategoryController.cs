using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.Services;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly ExamAttemptRepository _attemptRepository;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public CategoryController(CategoryRepository categoryRepository, ExamAttemptRepository attemptRepository,
            AdminNotifier notifier, IMapper mapper, INotyfService notyf)
        {
            _categoryRepository = categoryRepository;
            _attemptRepository = attemptRepository;
            _notifier = notifier;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllWithExamsAsync();
            return View(_mapper.Map<List<CategoryModel>>(categories));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoryModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var category = _mapper.Map<Category>(model);
            category.Id = 0;
            category.Description = model.Description ?? string.Empty;
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);

            _notyf.Success("Kategori Eklendi.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                _notyf.Error("Kategori bulunamadı.");
                return RedirectToAction("Index");
            }

            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null)
            {
                _notyf.Error("Kategori bulunamadı.");
                return RedirectToAction("Index");
            }

            category.Name = model.Name;
            category.Description = model.Description ?? string.Empty;
            category.ColorCode = model.ColorCode;
            category.IconClass = model.IconClass;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);

            _notyf.Success("Kategori Güncellendi.");
            return RedirectToAction("Index");
        }

        // AJAX: SweetAlert2 onayından sonra çağrılır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdWithExamsAsync(id);
            if (category == null)
                return Json(new { success = false, message = "Kategori bulunamadı." });

            var name = category.Name;

            // Exam -> ExamAttempt ilişkisi Restrict olduğu için önce kategoriye bağlı sınavların denemeleri
            // (cevaplarıyla birlikte) temizlenir; böylece FK hatası oluşmaz.
            await _attemptRepository.DeleteByCategoryIdAsync(id);
            await _categoryRepository.DeleteAsync(id);

            await _notifier.ExamChangedAsync("Kategori silindi", $"\"{name}\" kategorisi ve sınavları silindi.", "fa-solid fa-trash", "#ef4444");

            return Json(new { success = true, message = $"\"{name}\" kategorisi silindi." });
        }
    }
}
