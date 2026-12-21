namespace SinavPro.ViewModels
{
    public class AdminResultsModel
    {
        public int TotalAttempts { get; set; }
        public int PassedAttempts { get; set; }
        public int FailedAttempts { get; set; }
        public int PassRate { get; set; }
        public int AverageScore { get; set; }

        public List<ExamStatModel> ExamStats { get; set; } = new();
        public List<AttemptHistoryModel> Attempts { get; set; } = new();

        // Filtreler
        public int? ExamId { get; set; }
        public string? Status { get; set; }
        public string? Search { get; set; }
        public List<ExamStatModel> ExamOptions { get; set; } = new();
    }

    public class ExamStatModel
    {
        public int ExamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColor { get; set; } = "#4e73df";
        public int AttemptCount { get; set; }
        public int AverageScore { get; set; }
        public int PassRate { get; set; }
    }
}
