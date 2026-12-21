using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SinavPro.Models;

namespace SinavPro.Services
{
    /// <summary>Oturum çerezine Ad Soyad ve fotoğraf claim'lerini ekler (layout'larda kullanılır).</summary>
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsPrincipalFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
            IOptions<IdentityOptions> options) : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName ?? string.Empty));
            identity.AddClaim(new Claim("PhotoUrl", string.IsNullOrWhiteSpace(user.PhotoUrl) ? "no-img.png" : user.PhotoUrl));
            return identity;
        }
    }
}
