namespace SinavPro.Models
{
    /// <summary>Bir kullanıcının bir sınavı çözme denemesi (geçmiş + sonuç).</summary>
    public class ExamAttempt : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }

        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.Now;
        /// <summary>Süre dolunca sunucu tarafında kontrol edilir.</summary>
        public DateTime ExpiresAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public bool IsCompleted { get; set; }

        /// <summary>100 üzerinden yüzde puan (PassingScore ile karşılaştırılır).</summary>
        public int Score { get; set; }
        public int EarnedPoints { get; set; }
        public int TotalPoints { get; set; }
        public int CorrectCount { get; set; }
        public int WrongCount { get; set; }
        public int EmptyCount { get; set; }
        public bool IsPassed { get; set; }

        public ICollection<UserAnswer> Answers { get; set; } = new List<UserAnswer>();
    }
}
