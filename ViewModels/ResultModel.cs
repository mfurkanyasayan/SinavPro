namespace SinavPro.ViewModels
{
    /// <summary>AJAX / işlem sonuçları için ortak yanıt modeli (uy01 ile aynı).</summary>
    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
