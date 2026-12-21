using System.ComponentModel.DataAnnotations;

namespace SinavPro.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter girilebilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(500, ErrorMessage = "En fazla 500 karakter girilebilir.")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Renk Kodu")]
        [Required(ErrorMessage = "Renk Kodu Seçiniz!")]
        [RegularExpression("^#([0-9a-fA-F]{6})$", ErrorMessage = "Geçerli bir hex renk kodu giriniz (örn: #4e73df).")]
        public string ColorCode { get; set; } = "#4e73df";

        [Display(Name = "İkon (FontAwesome)")]
        [Required(ErrorMessage = "İkon Sınıfı Giriniz!")]
        [StringLength(60, ErrorMessage = "En fazla 60 karakter girilebilir.")]
        public string IconClass { get; set; } = "fas fa-folder";

        // Sadece listeleme için (formdan gelmez)
        [Display(Name = "Sınav Sayısı")]
        public int ExamCount { get; set; }
    }
}
