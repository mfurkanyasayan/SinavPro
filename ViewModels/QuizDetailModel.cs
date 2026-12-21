namespace SinavPro.ViewModels
{
    /// <summary>Sınav detay sayfası (kurallar, önceki en iyi skor, devam eden deneme).</summary>
    public class QuizDetailModel
    {
        public ExamModel Exam { get; set; } = new();
        public int TotalPoints { get; set; }
        public int? BestScore { get; set; }
        public bool BestPassed { get; set; }
        public int AttemptCount { get; set; }
        public int? InProgressAttemptId { get; set; }
        public List<AttemptHistoryModel> RecentAttempts { get; set; } = new();
    }
}
