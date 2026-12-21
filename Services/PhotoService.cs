namespace SinavPro.Services
{
    /// <summary>Profil fotoğrafı doğrulama/kaydetme (wwwroot/userPhotos).</summary>
    public class PhotoService
    {
        public const string DefaultPhoto = "no-img.png";
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxSize = 2 * 1024 * 1024; // 2 MB

        private readonly IWebHostEnvironment _env;

        public PhotoService(IWebHostEnvironment env) => _env = env;

        /// <summary>Hata varsa Türkçe mesaj, yoksa null döner.</summary>
        public string? Validate(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return "Sadece JPG, PNG, GIF veya WEBP uzantılı fotoğraflar yüklenebilir.";

            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                return "Yüklenen dosya bir görsel değil.";

            if (file.Length > MaxSize)
                return "Fotoğraf boyutu en fazla 2 MB olabilir.";

            return null;
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "userPhotos");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }

        public void Delete(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || fileName == DefaultPhoto) return;

            // Yol gezintisini (../) engelle: sadece dosya adı kullanılır
            var path = Path.Combine(_env.WebRootPath, "userPhotos", Path.GetFileName(fileName));
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
