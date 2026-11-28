namespace SinavPro.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        /// <summary>Hex renk kodu, örn: #4e73df</summary>
        public string ColorCode { get; set; } = "#4e73df";
        /// <summary>FontAwesome ikon sınıfı, örn: fas fa-code</summary>
        public string IconClass { get; set; } = "fas fa-folder";

        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
