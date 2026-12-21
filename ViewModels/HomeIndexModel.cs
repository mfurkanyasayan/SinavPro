namespace SinavPro.ViewModels
{
    /// <summary>Genel arayüz vitrin sayfası.</summary>
    public class HomeIndexModel
    {
        public List<CategoryModel> Categories { get; set; } = new();
        public List<ExamModel> Exams { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public string? Search { get; set; }
        public int TotalExams { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalUsers { get; set; }
    }
}
