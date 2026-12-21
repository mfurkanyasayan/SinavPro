namespace SinavPro.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCategories { get; set; }
        public int TotalExams { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalUsers { get; set; }
        public int TotalAttempts { get; set; }
        public int PassedAttempts { get; set; }
        public int OnlineUsers { get; set; }

        public int PublishedExams { get; set; }
        public int DraftExams { get; set; }

        public int EasyExams { get; set; }
        public int MediumExams { get; set; }
        public int HardExams { get; set; }

        public List<ExamModel> RecentExams { get; set; } = new();
        public List<AttemptHistoryModel> RecentAttempts { get; set; } = new();
        public List<CategoryStat> CategoryStats { get; set; } = new();
    }

    public class CategoryStat
    {
        public string Name { get; set; } = string.Empty;
        public string ColorCode { get; set; } = "#4e73df";
        public string IconClass { get; set; } = "fas fa-folder";
        public int ExamCount { get; set; }
        public int QuestionCount { get; set; }
    }
}
