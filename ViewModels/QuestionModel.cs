using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SinavPro.ViewModels
{
    public class QuestionModel : BaseModel
    {
        [Display(Name = "Soru Metni")]
        [Required(ErrorMessage = "Soru Metni Giriniz!")]
        [StringLength(1000, ErrorMessage = "En fazla 1000 karakter girilebilir.")]
        public string Text { get; set; } = string.Empty;

        [Display(Name = "Soru Görseli")]
        public string? ImageUrl { get; set; }

        // Görsel yükleme (opsiyonel)
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "A Şıkkı")]
        [Required(ErrorMessage = "A Şıkkını Giriniz!")]
        [StringLength(300, ErrorMessage = "En fazla 300 karakter girilebilir.")]
        public string OptionA { get; set; } = string.Empty;

        [Display(Name = "B Şıkkı")]
        [Required(ErrorMessage = "B Şıkkını Giriniz!")]
        [StringLength(300, ErrorMessage = "En fazla 300 karakter girilebilir.")]
        public string OptionB { get; set; } = string.Empty;

        [Display(Name = "C Şıkkı")]
        [Required(ErrorMessage = "C Şıkkını Giriniz!")]
        [StringLength(300, ErrorMessage = "En fazla 300 karakter girilebilir.")]
        public string OptionC { get; set; } = string.Empty;

        [Display(Name = "D Şıkkı")]
        [Required(ErrorMessage = "D Şıkkını Giriniz!")]
        [StringLength(300, ErrorMessage = "En fazla 300 karakter girilebilir.")]
        public string OptionD { get; set; } = string.Empty;

        [Display(Name = "Doğru Cevap")]
        [Required(ErrorMessage = "Doğru Cevabı Seçiniz!")]
        [RegularExpression("^[ABCD]$", ErrorMessage = "Doğru cevap A, B, C veya D olmalıdır.")]
        public string CorrectOption { get; set; } = "A";

        [Display(Name = "Puan")]
        [Range(1, 100, ErrorMessage = "Puan 1 ile 100 arasında olmalıdır.")]
        public int Points { get; set; } = 10;

        [Display(Name = "Sınav")]
        [Range(1, int.MaxValue, ErrorMessage = "Sınav Seçiniz!")]
        public int ExamId { get; set; }

        // Listeleme alanı
        public string ExamTitle { get; set; } = string.Empty;

        // Dropdown için
        public List<SelectListItem> Exams { get; set; } = new();
    }
}
