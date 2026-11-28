namespace SinavPro.Models
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = "no-img.png";
        /// <summary>"Admin" veya "User"</summary>
        public string Role { get; set; } = "User";
    }
}
