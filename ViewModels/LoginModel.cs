using System.ComponentModel.DataAnnotations;

namespace SinavPro.ViewModels
{
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı veya E-Posta")]
        [Required(ErrorMessage = "Kullanıcı Adı veya E-Posta Giriniz!")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni Hatırla")]
        public bool KeepMe { get; set; }
    }
}
