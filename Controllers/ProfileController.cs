using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.Services;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ExamAttemptRepository _attemptRepository;
        private readonly PhotoService _photoService;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public ProfileController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
            ExamAttemptRepository attemptRepository, PhotoService photoService, IMapper mapper, INotyfService notyf)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _attemptRepository = attemptRepository;
            _photoService = photoService;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index(string? tab)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            return View(await BuildPageAsync(user, tab ?? "profil"));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Profile")] ProfileModel profile)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            var photoError = _photoService.Validate(profile.PhotoFile);
            if (photoError != null)
                ModelState.AddModelError("Profile.PhotoFile", photoError);

            // Parola alanları bu formda yok; onların doğrulama hatalarını yok say
            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Password")).ToList())
                ModelState.Remove(key);

            if (!ModelState.IsValid)
            {
                var invalid = await BuildPageAsync(user, "profil");
                invalid.Profile.FullName = profile.FullName;
                invalid.Profile.Email = profile.Email;
                return View("Index", invalid);
            }

            user.FullName = profile.FullName.Trim();
            user.Email = profile.Email.Trim();

            string? oldPhoto = null;
            if (profile.PhotoFile != null && profile.PhotoFile.Length > 0)
            {
                oldPhoto = user.PhotoUrl;
                user.PhotoUrl = await _photoService.SaveAsync(profile.PhotoFile);
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                if (oldPhoto != null)                                          // yeni yüklenen fotoğrafı geri al
                {
                    _photoService.Delete(user.PhotoUrl);
                    user.PhotoUrl = oldPhoto;
                }
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                var failed = await BuildPageAsync(user, "profil");
                failed.Profile.FullName = profile.FullName;
                failed.Profile.Email = profile.Email;
                return View("Index", failed);
            }

            if (oldPhoto != null) _photoService.Delete(oldPhoto);

            await _signInManager.RefreshSignInAsync(user);   // çerezdeki ad/fotoğraf claim'lerini yeniler
            _notyf.Success("Profil bilgileriniz güncellendi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordModel password)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            // Profil formu alanlarını yok say
            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Profile")).ToList())
                ModelState.Remove(key);

            if (ModelState.IsValid)
            {
                var result = await _userManager.ChangePasswordAsync(user, password.CurrentPassword, password.NewPassword);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);
                    _notyf.Success("Parolanız değiştirildi.");
                    return RedirectToAction(nameof(Index), new { tab = "parola" });
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("Password.NewPassword", error.Description);
            }

            var page = await BuildPageAsync(user, "parola");
            return View("Index", page);
        }

        private async Task<ProfilePageModel> BuildPageAsync(AppUser user, string tab)
        {
            var attempts = await _attemptRepository.GetByUserIdAsync(user.Id);
            var completed = attempts.Where(a => a.IsCompleted).ToList();

            var profile = _mapper.Map<ProfileModel>(user);
            profile.TotalAttempts = completed.Count;
            profile.PassedAttempts = completed.Count(a => a.IsPassed);
            profile.AverageScore = completed.Count == 0 ? 0 : (int)Math.Round(completed.Average(a => a.Score));

            return new ProfilePageModel
            {
                Profile = profile,
                History = _mapper.Map<List<AttemptHistoryModel>>(attempts),
                ActiveTab = tab is "parola" or "gecmis" ? tab : "profil"
            };
        }
    }
}
