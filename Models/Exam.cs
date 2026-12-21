namespace SinavPro.Models
{
    public class Exam : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public int PassingScore { get; set; }
        /// <summary>Kolay, Orta, Zor</summary>
        public string Difficulty { get; set; } = "Orta";
        public bool IsPublished { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<ExamAttempt> Attempts { get; set; } = new List<ExamAttempt>();
    }
}
