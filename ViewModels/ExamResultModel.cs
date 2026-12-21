namespace SinavPro.ViewModels
{
    /// <summary>Sınav sonuç sayfası.</summary>
    public class ExamResultModel
    {
        public int AttemptId { get; set; }
        public int ExamId { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColor { get; set; } = "#4e73df";
        public string CategoryIcon { get; set; } = "fas fa-folder";
        public string UserFullName { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public int SpentMinutes { get; set; }

        public int Score { get; set; }
        public int PassingScore { get; set; }
        public bool IsPassed { get; set; }
        public int EarnedPoints { get; set; }
        public int TotalPoints { get; set; }
        public int CorrectCount { get; set; }
        public int WrongCount { get; set; }
        public int EmptyCount { get; set; }

        public List<AnswerResultModel> Answers { get; set; } = new();
    }

    public class AnswerResultModel
    {
        public int Order { get; set; }
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string? SelectedOption { get; set; }
        public string CorrectOption { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int Points { get; set; }
        public int EarnedPoints { get; set; }
    }

    /// <summary>"Geçmiş sınavlarım" listesi ve admin son denemeler.</summary>
    public class AttemptHistoryModel
    {
        public int AttemptId { get; set; }
        public int ExamId { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColor { get; set; } = "#4e73df";
        public string CategoryIcon { get; set; } = "fas fa-folder";
        public string UserName { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public bool IsCompleted { get; set; }
        public int Score { get; set; }
        public bool IsPassed { get; set; }
        public int CorrectCount { get; set; }
        public int WrongCount { get; set; }
        public int EmptyCount { get; set; }
    }
}
