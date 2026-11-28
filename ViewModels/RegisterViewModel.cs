using System.ComponentModel.DataAnnotations;

namespace SinavPro.ViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad Giriniz!")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad Soyad 3 ile 100 karakter arasında olmalıdır.")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı Adı 3 ile 50 karakter arasında olmalıdır.")]
        [RegularExpression("^[a-zA-Z0-9_.]+$", ErrorMessage = "Kullanıcı Adı sadece harf, rakam, nokta ve alt çizgi içerebilir.")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-posta adresi giriniz!")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre Giriniz!")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Şifre Tekrar")]
        [Required(ErrorMessage = "Şifre Tekrarını Giriniz!")]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor!")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
