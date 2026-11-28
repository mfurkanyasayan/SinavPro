using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SinavPro.ViewModels
{
    public class ExamModel : BaseModel
    {
        [Display(Name = "Sınav Başlığı")]
        [Required(ErrorMessage = "Sınav Başlığı Giriniz!")]
        [StringLength(150, ErrorMessage = "En fazla 150 karakter girilebilir.")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(1000, ErrorMessage = "En fazla 1000 karakter girilebilir.")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Süre (Dakika)")]
        [Range(1, 300, ErrorMessage = "Süre 1 ile 300 dakika arasında olmalıdır.")]
        public int DurationMinutes { get; set; } = 30;

        [Display(Name = "Geçme Puanı")]
        [Range(0, 100, ErrorMessage = "Geçme puanı 0 ile 100 arasında olmalıdır.")]
        public int PassingScore { get; set; } = 50;

        [Display(Name = "Zorluk")]
        [Required(ErrorMessage = "Zorluk Seçiniz!")]
        [RegularExpression("^(Kolay|Orta|Zor)$", ErrorMessage = "Zorluk Kolay, Orta veya Zor olmalıdır.")]
        public string Difficulty { get; set; } = "Orta";

        [Display(Name = "Yayında")]
        public bool IsPublished { get; set; }

        [Display(Name = "Kategori")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        // Listeleme / görüntüleme alanları
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColor { get; set; } = "#4e73df";
        public string CategoryIcon { get; set; } = "fas fa-folder";
        public int QuestionCount { get; set; }

        // Dropdown için
        public List<SelectListItem> Categories { get; set; } = new();
    }
}
