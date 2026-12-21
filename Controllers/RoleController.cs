using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.ViewModels;

namespace SinavPro.Controllers
{
    /// <summary>Rol ve kullanıcı-rol yönetimi (yalnızca Admin).</summary>
    [Authorize(Roles = RoleNames.Admin)]
    public class RoleController : Controller
    {
        private static readonly string[] CoreRoles = { RoleNames.Admin, RoleNames.User };

        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ExamAttemptRepository _attemptRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager, ExamAttemptRepository attemptRepository,
            IMapper mapper, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _attemptRepository = attemptRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        private static bool IsCore(string? name) => CoreRoles.Contains(name, StringComparer.OrdinalIgnoreCase);

        // ---------- ROLLER ----------
        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var models = new List<RoleModel>();
            foreach (var role in roles)
            {
                var model = _mapper.Map<RoleModel>(role);
                model.UserCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count;
                model.IsCore = IsCore(role.Name);
                models.Add(model);
            }
            return View(models);
        }

        [HttpGet]
        public IActionResult Create() => View(new RoleModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _roleManager.CreateAsync(new AppRole { Name = model.Name.Trim() });
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(nameof(model.Name), e.Description);
                return View(model);
            }

            _notyf.Success("Rol eklendi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                _notyf.Error("Rol bulunamadı.");
                return RedirectToAction(nameof(Index));
            }
            if (IsCore(role.Name))
            {
                _notyf.Warning("Admin ve User çekirdek rolleri yeniden adlandırılamaz.");
                return RedirectToAction(nameof(Index));
            }

            var model = _mapper.Map<RoleModel>(role);
            model.UserCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoleModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null)
            {
                _notyf.Error("Rol bulunamadı.");
                return RedirectToAction(nameof(Index));
            }
            if (IsCore(role.Name) || IsCore(model.Name.Trim()))
            {
                _notyf.Error("Admin ve User çekirdek rolleri yeniden adlandırılamaz; çekirdek rol adı da kullanılamaz.");
                return RedirectToAction(nameof(Index));
            }

            role.Name = model.Name.Trim();
            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(nameof(model.Name), e.Description);
                return View(model);
            }

            _notyf.Success("Rol güncellendi.");
            return RedirectToAction(nameof(Index));
        }

        // AJAX: SweetAlert2 onayı sonrası
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return Json(new { success = false, message = "Rol bulunamadı." });

            if (IsCore(role.Name))
                return Json(new { success = false, message = "Admin ve User çekirdek rolleri silinemez." });

            var userCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count;
            if (userCount > 0)
                return Json(new { success = false, message = $"Bu role atanmış {userCount} kullanıcı var. Önce kullanıcılardan rolü kaldırın." });

            var result = await _roleManager.DeleteAsync(role);
            return result.Succeeded
                ? Json(new { success = true, message = $"\"{role.Name}\" rolü silindi." })
                : Json(new { success = false, message = string.Join(" ", result.Errors.Select(e => e.Description)) });
        }

        // ---------- KULLANICILAR ----------
        public async Task<IActionResult> Users(string? q)
        {
            var query = _userManager.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(u => u.UserName!.Contains(term) || u.Email!.Contains(term) || u.FullName.Contains(term));
            }

            var users = await query.OrderBy(u => u.UserName).ToListAsync();
            var attempts = (await _attemptRepository.GetAllCompletedAsync()).GroupBy(a => a.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            var list = new List<UserModel>();
            foreach (var u in users)
            {
                var m = _mapper.Map<UserModel>(u);
                m.Roles = (await _userManager.GetRolesAsync(u)).ToList();
                m.IsLocked = await _userManager.IsLockedOutAsync(u);
                m.LockoutEnd = u.LockoutEnd?.LocalDateTime;
                m.AttemptCount = attempts.TryGetValue(u.Id, out var c) ? c : 0;
                list.Add(m);
            }

            ViewBag.Query = q;
            ViewBag.CurrentUserId = _userManager.GetUserId(User);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Assign(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Kullanıcı bulunamadı.");
                return RedirectToAction(nameof(Users));
            }
            return View(await BuildAssignModelAsync(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(RoleAssignModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                _notyf.Error("Kullanıcı bulunamadı.");
                return RedirectToAction(nameof(Users));
            }

            // İstemciden gelen rol adlarına güvenme: sadece veritabanındaki rollerle eşleştir
            var allRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
            var selected = model.Roles.Where(r => r.Selected && allRoles.Contains(r.RoleName)).Select(r => r.RoleName).Distinct().ToList();
            var current = (await _userManager.GetRolesAsync(user)).ToList();

            var toAdd = selected.Except(current).ToList();
            var toRemove = current.Except(selected).ToList();

            var isSelf = user.Id == _userManager.GetUserId(User);
            var removingAdmin = toRemove.Contains(RoleNames.Admin);

            // Kendi Admin rolünü yanlışlıkla kaldırmasın
            if (isSelf && removingAdmin)
            {
                _notyf.Error("Kendi Admin rolünüzü kaldıramazsınız.");
                return View(await BuildAssignModelAsync(user));
            }

            // Sistemde en az bir Admin kalmalı
            if (removingAdmin && (await _userManager.GetUsersInRoleAsync(RoleNames.Admin)).Count <= 1)
            {
                _notyf.Error("Sistemdeki son Admin'in rolü kaldırılamaz.");
                return View(await BuildAssignModelAsync(user));
            }

            if (selected.Count == 0)
            {
                _notyf.Error("Kullanıcıya en az bir rol atanmalıdır.");
                return View(await BuildAssignModelAsync(user));
            }

            if (toRemove.Count > 0)
            {
                var r = await _userManager.RemoveFromRolesAsync(user, toRemove);
                if (!r.Succeeded) { _notyf.Error(string.Join(" ", r.Errors.Select(e => e.Description))); return View(await BuildAssignModelAsync(user)); }
            }
            if (toAdd.Count > 0)
            {
                var r = await _userManager.AddToRolesAsync(user, toAdd);
                if (!r.Succeeded) { _notyf.Error(string.Join(" ", r.Errors.Select(e => e.Description))); return View(await BuildAssignModelAsync(user)); }
            }

            // Güvenlik damgası yenilenir: kullanıcının açık oturumu yeni rolleri en geç birkaç dakika içinde alır
            await _userManager.UpdateSecurityStampAsync(user);
            if (isSelf) await _signInManager.RefreshSignInAsync(user);

            _notyf.Success($"{user.UserName} kullanıcısının rolleri güncellendi.");
            return RedirectToAction(nameof(Users));
        }

        // AJAX: kilitli hesabın kilidini aç
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
            return Json(new { success = true, message = $"{user.UserName} hesabının kilidi açıldı." });
        }

        private async Task<RoleAssignModel> BuildAssignModelAsync(AppUser user)
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();

            return new RoleAssignModel
            {
                UserId = user.Id,
                UserName = user.UserName ?? string.Empty,
                FullName = user.FullName,
                Roles = roles.Select(r => new RoleAssignItem
                {
                    RoleId = r.Id,
                    RoleName = r.Name!,
                    Selected = userRoles.Contains(r.Name!)
                }).ToList()
            };
        }
    }
}
