using System.ComponentModel.DataAnnotations;

namespace SinavPro.ViewModels
{
    public class RegisterModel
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

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta adresi giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Parola Tekrar")]
        [Required(ErrorMessage = "Parola Tekrar Giriniz!")]
        [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor!")]
        public string PasswordConfirm { get; set; } = string.Empty;

        [Display(Name = "Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }
    }
}
