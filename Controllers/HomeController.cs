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
    public class HomeController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly ExamRepository _examRepository;
        private readonly PhotoService _photoService;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public HomeController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager,
            ExamRepository examRepository, PhotoService photoService, AdminNotifier notifier,
            IMapper mapper, INotyfService notyf)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _examRepository = examRepository;
            _photoService = photoService;
            _notifier = notifier;
            _mapper = mapper;
            _notyf = notyf;
        }

        // ---------- GENEL ARAYÜZ (Vitrin) ----------
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? categoryId, string? q)
        {
            // Sadece yayında + aktif kategori + en az 1 sorusu olan sınavlar
            var exams = await _examRepository.GetPublishedAsync();
            var visible = exams
                .Where(e => e.Category != null && e.Category.IsActive && e.Questions.Any(x => x.IsActive))
                .ToList();

            var categories = _mapper.Map<List<CategoryModel>>(
                visible.Select(e => e.Category!).DistinctBy(c => c.Id).OrderBy(c => c.Name).ToList());
            foreach (var c in categories)
                c.ExamCount = visible.Count(e => e.CategoryId == c.Id);

            var model = new HomeIndexModel
            {
                Categories = categories,
                Exams = _mapper.Map<List<ExamModel>>(visible),
                SelectedCategoryId = categoryId,
                Search = q,
                TotalExams = visible.Count,
                TotalQuestions = visible.Sum(e => e.Questions.Count),
                TotalUsers = await _userManager.Users.CountAsync()
            };
            return View(model);
        }

        // ---------- GİRİŞ ----------
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectByRole(User.IsInRole(RoleNames.Admin));

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            // Kullanıcı adı VEYA e-posta ile giriş
            var login = model.UserName.Trim();
            var user = login.Contains('@')
                ? await _userManager.FindByEmailAsync(login)
                : await _userManager.FindByNameAsync(login);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı / e-posta veya parola hatalı!");
                _notyf.Error("Kullanıcı adı / e-posta veya parola hatalı!");
                return View(model);
            }

            // lockoutOnFailure: true -> 3 hatalı denemede hesap 3 dakika kilitlenir
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                _notyf.Success($"Hoş geldiniz, {user.FullName}!");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectByRole(await _userManager.IsInRoleAsync(user, RoleNames.Admin));
            }

            if (result.IsLockedOut)
            {
                var end = await _userManager.GetLockoutEndDateAsync(user);
                var remaining = end.HasValue ? end.Value - DateTimeOffset.UtcNow : TimeSpan.FromMinutes(3);
                var minutes = Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes));
                var msg = $"Çok fazla hatalı deneme yaptınız. Hesabınız yaklaşık {minutes} dakika kilitlendi, lütfen daha sonra tekrar deneyin.";
                ModelState.AddModelError(string.Empty, msg);
                _notyf.Warning(msg);
                return View(model);
            }

            if (result.IsNotAllowed)
            {
                ModelState.AddModelError(string.Empty, "Bu hesapla giriş yapılmasına izin verilmiyor.");
                return View(model);
            }

            var max = _userManager.Options.Lockout.MaxFailedAccessAttempts;
            var left = Math.Max(0, max - await _userManager.GetAccessFailedCountAsync(user));
            var failMsg = $"Kullanıcı adı / e-posta veya parola hatalı! Kalan deneme hakkı: {left}";
            ModelState.AddModelError(string.Empty, failMsg);
            _notyf.Error(failMsg);
            return View(model);
        }

        // ---------- ÜYELİK (REGISTER) ----------
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectByRole(User.IsInRole(RoleNames.Admin));

            return View(new RegisterModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            var photoError = _photoService.Validate(model.PhotoFile);
            if (photoError != null)
                ModelState.AddModelError(nameof(model.PhotoFile), photoError);

            if (!ModelState.IsValid)
                return View(model);

            var user = _mapper.Map<AppUser>(model);
            user.FullName = model.FullName.Trim();
            user.UserName = model.UserName.Trim();
            user.Email = model.Email.Trim();
            user.PhotoUrl = PhotoService.DefaultPhoto;
            user.Created = DateTime.Now;

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                _notyf.Error("Kayıt oluşturulamadı. Lütfen hataları düzeltin.");
                return View(model);
            }

            // Varsayılan rol: "User"
            var roleResult = await _userManager.AddToRoleAsync(user, RoleNames.User);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                ModelState.AddModelError(string.Empty, "Rol atanamadı, kayıt iptal edildi. Lütfen yöneticiye başvurun.");
                return View(model);
            }

            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                user.PhotoUrl = await _photoService.SaveAsync(model.PhotoFile);
                await _userManager.UpdateAsync(user);
            }

            await _notifier.UserRegisteredAsync(user);

            _notyf.Success("Kaydınız oluşturuldu. Şimdi giriş yapabilirsiniz.");
            return RedirectToAction(nameof(Login));
        }

        // ---------- ÇIKIŞ / YETKİ / HATA ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _notyf.Information("Oturum kapatıldı.");
            return RedirectToAction(nameof(Login));
        }

        // Adres çubuğundan /Home/Logout açılırsa oturumu kapatmadan ana sayfaya yönlendir
        [HttpGet]
        [ActionName("Logout")]
        public IActionResult LogoutGet() => RedirectToAction(nameof(Index));

        [AllowAnonymous]
        public IActionResult AccessDenied() => View();

        [AllowAnonymous]
        public IActionResult Error() => View();

        private IActionResult RedirectByRole(bool isAdmin) =>
            isAdmin ? RedirectToAction("Index", "Admin") : RedirectToAction("Index", "Home");
    }
}
