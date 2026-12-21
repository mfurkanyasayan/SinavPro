using Microsoft.AspNetCore.Identity;

namespace SinavPro.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = "no-img.png";
        public DateTime Created { get; set; } = DateTime.Now;

        public ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();
    }
}
