using System.ComponentModel.DataAnnotations;

namespace SinavPro.ViewModels
{
    public class RoleModel
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol Adı Giriniz!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Rol adı 2 ile 50 karakter arasında olmalıdır.")]
        public string Name { get; set; } = string.Empty;

        public int UserCount { get; set; }

        /// <summary>Admin / User çekirdek rolleri: silinemez ve yeniden adlandırılamaz.</summary>
        public bool IsCore { get; set; }
    }

    /// <summary>Bir kullanıcıya rol atama ekranı.</summary>
    public class RoleAssignModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public List<RoleAssignItem> Roles { get; set; } = new();
    }

    public class RoleAssignItem
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public bool Selected { get; set; }
    }
}
