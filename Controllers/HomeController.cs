using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinavPro.Helpers;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly ExamRepository _examRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public HomeController(UserRepository userRepository, ExamRepository examRepository,
            IMapper mapper, INotyfService notyf)
        {
            _userRepository = userRepository;
            _examRepository = examRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        // ---------- GENEL ARAYÜZ (Vitrin) ----------
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllWithDetailsAsync();

            // Sadece yayında + aktif sınavlar (kategorisi de aktif olmalı)
            var published = exams
                .Where(e => e.IsPublished && e.IsActive && e.Category != null && e.Category.IsActive)
                .OrderByDescending(e => e.Created)
                .ToList();

            return View(_mapper.Map<List<ExamModel>>(published));
        }

        // ---------- GİRİŞ ----------
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectByRole(User.IsInRole(AppRoles.Admin) ? AppRoles.Admin : AppRoles.User);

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

            var hashedpass = PasswordHelper.MD5Hash(model.Password);
            var user = await _userRepository.LoginAsync(model.UserName, hashedpass);

            if (user == null)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserName", user.UserName),
                new Claim("PhotoUrl", user.PhotoUrl ?? "no-img.png")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var props = new AuthenticationProperties
            {
                IsPersistent = model.KeepMe,
                ExpiresUtc = model.KeepMe ? DateTimeOffset.UtcNow.AddDays(7) : null
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

            _notyf.Success($"Hoş geldiniz, {user.FullName}!");

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Admin -> /Admin/Index , User -> /Home/Index
            return RedirectByRole(user.Role);
        }

        // ---------- ÜYELİK (REGISTER) ----------
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectByRole(User.IsInRole(AppRoles.Admin) ? AppRoles.Admin : AppRoles.User);

            return View(new RegisterViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userName = model.UserName.Trim();
            var email = model.Email.Trim();

            if (await _userRepository.GetByUserNameAsync(userName) != null)
            {
                ModelState.AddModelError(nameof(model.UserName), "Bu Kullanıcı Adı kullanılıyor!");
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }

            if (await _userRepository.GetByEmailAsync(email) != null)
            {
                ModelState.AddModelError(nameof(model.Email), "Bu E-posta Adresi kayıtlı!");
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var user = _mapper.Map<User>(model);
            user.FullName = model.FullName.Trim();
            user.UserName = userName;
            user.Email = email;
            user.Password = PasswordHelper.MD5Hash(model.Password);   // MD5 + Salt
            user.Role = AppRoles.User;                                 // varsayılan rol
            user.PhotoUrl = "no-img.png";
            user.IsActive = true;
            user.Created = DateTime.Now;
            user.Updated = DateTime.Now;

            await _userRepository.AddAsync(user);

            _notyf.Success("Kaydınız oluşturuldu. Şimdi giriş yapabilirsiniz.");
            return RedirectToAction("Login");
        }

        // ---------- ÇIKIŞ / YETKİ / HATA ----------
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _notyf.Information("Oturum kapatıldı.");
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return View();
        }

        private IActionResult RedirectByRole(string role)
        {
            return role == AppRoles.Admin
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");
        }
    }
}
