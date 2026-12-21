namespace SinavPro.ViewModels
{
    /// <summary>Sınav çözme ekranı. DİKKAT: doğru cevap (CorrectOption) bilerek burada YOK.</summary>
    public class ExamTakeModel
    {
        public int AttemptId { get; set; }
        public int ExamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryColor { get; set; } = "#4e73df";
        public int DurationMinutes { get; set; }
        public int RemainingSeconds { get; set; }
        public List<ExamQuestionModel> Questions { get; set; } = new();
    }

    public class ExamQuestionModel
    {
        public int QuestionId { get; set; }
        public int Order { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public int Points { get; set; }
        public string? SelectedOption { get; set; }
    }

    /// <summary>Sınav bitirilirken gönderilen cevaplar.</summary>
    public class ExamSubmitModel
    {
        public int AttemptId { get; set; }
        public List<AnswerItemModel> Answers { get; set; } = new();
    }

    public class AnswerItemModel
    {
        public int QuestionId { get; set; }
        public string? SelectedOption { get; set; }
    }
}
