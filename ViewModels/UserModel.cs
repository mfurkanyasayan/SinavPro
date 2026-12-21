using System.ComponentModel.DataAnnotations;

namespace SinavPro.ViewModels
{
    /// <summary>Admin panelindeki kullanıcı listesi / düzenleme modeli.</summary>
    public class UserModel
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad Giriniz!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta adresi giriniz!")]
        public string Email { get; set; } = string.Empty;

        /// <summary>Yeni kullanıcı eklerken zorunlu, güncellemede boşsa değişmez.</summary>
        [Display(Name = "Parola")]
        public string? Password { get; set; }

        [Display(Name = "Fotoğraf")]
        public string PhotoUrl { get; set; } = "no-img.png";
        public IFormFile? PhotoFile { get; set; }

        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new();

        public bool IsLocked { get; set; }
        public DateTime? LockoutEnd { get; set; }
        public DateTime Created { get; set; }
        public int AttemptCount { get; set; }
    }
}
