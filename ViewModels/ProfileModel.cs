using System.ComponentModel.DataAnnotations;

namespace SinavPro.ViewModels
{
    public class ProfileModel
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad Giriniz!")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad Soyad 3 ile 100 karakter arasında olmalıdır.")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta adresi giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Fotoğraf")]
        public string PhotoUrl { get; set; } = "no-img.png";
        public IFormFile? PhotoFile { get; set; }

        // Profil sayfasındaki özet istatistikler (formdan gelmez)
        public int TotalAttempts { get; set; }
        public int PassedAttempts { get; set; }
        public int AverageScore { get; set; }
    }

    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut Parolayı Giriniz!")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni Parolayı Giriniz!")]
        public string NewPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni Parola Tekrarını Giriniz!")]
        [Compare(nameof(NewPassword), ErrorMessage = "Parolalar eşleşmiyor!")]
        public string NewPasswordConfirm { get; set; } = string.Empty;
    }
}

namespace SinavPro.ViewModels
{
    /// <summary>Profil sayfası: bilgiler + parola + sınav geçmişi sekmeleri.</summary>
    public class ProfilePageModel
    {
        public ProfileModel Profile { get; set; } = new();
        public ChangePasswordModel Password { get; set; } = new();
        public List<AttemptHistoryModel> History { get; set; } = new();
        /// <summary>"profil", "parola" veya "gecmis"</summary>
        public string ActiveTab { get; set; } = "profil";
    }
}
