namespace SinavPro.Models
{
    /// <summary>Bir denemedeki tek bir sorunun cevabı.</summary>
    public class UserAnswer : BaseEntity
    {
        public int ExamAttemptId { get; set; }
        public ExamAttempt? ExamAttempt { get; set; }

        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        /// <summary>"A", "B", "C", "D" veya boş bırakıldıysa null.</summary>
        public string? SelectedOption { get; set; }
        public bool IsCorrect { get; set; }
        public int EarnedPoints { get; set; }
    }
}
