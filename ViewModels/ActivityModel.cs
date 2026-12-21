namespace SinavPro.ViewModels
{
    /// <summary>Admin panelindeki sayaçların anlık değerleri (SignalR ile gönderilir).</summary>
    public class StatsModel
    {
        public int TotalUsers { get; set; }
        public int TotalExams { get; set; }
        public int PublishedExams { get; set; }
        public int DraftExams { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalCategories { get; set; }
        public int TotalAttempts { get; set; }
        public int PassedAttempts { get; set; }
        public int PassRate { get; set; }
    }

    /// <summary>"Son Aktiviteler" listesine düşen canlı olay (yalnızca Admins grubuna gider).</summary>
    public class ActivityModel
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Icon { get; set; } = "fa-solid fa-bell";
        public string Color { get; set; } = "#6366f1";
        public string Time { get; set; } = string.Empty;
        public StatsModel Stats { get; set; } = new();
    }
}
