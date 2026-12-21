namespace SinavPro.Models
{
    public class Question : BaseEntity
    {
        public string Text { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        /// <summary>"A", "B", "C" veya "D"</summary>
        public string CorrectOption { get; set; } = "A";
        public int Points { get; set; } = 10;

        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        public ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
    }
}
