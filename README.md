# 🎓 SınavPro – Online Sınav Portalı

İnternet Programcılığı I dersi final projesi.

**Konu:** Online Sınav Portalı (öğrenci numarasının son rakamı: **7**)

📺 Tanıtım videosu: [https://youtu.be/6gixVxI_y50](https://youtu.be/6gixVxI_y50)

SınavPro; öğrencilerin süreli çoktan seçmeli sınavları çözüp sonuçlarını takip ettiği, yöneticilerin ise kategori, sınav, soru, rol ve sonuçları canlı bir panelden yönettiği bir web uygulamasıdır.

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Çatı | ASP.NET Core MVC (.NET 7) |
| Veritabanı | SQL Server, Entity Framework Core 7 (Code-First, Migrations) |
| Veri erişimi | Repository deseni (`GenericRepository<T>` ve türevleri) |
| Kimlik doğrulama | ASP.NET Core Identity, cookie oturumu, rol yönetimi |
| Canlı bildirim | SignalR |
| Arayüz | Bootstrap 5.3, Font Awesome, jQuery, Chart.js, SweetAlert2 |
| Yardımcılar | AutoMapper, AspNetCoreHero.ToastNotification (Notyf) |

## Özellikler

### Öğrenci / genel arayüz

- Yayındaki sınavların kataloğu; kategori filtresi ve anlık arama
- Fotoğraflı üyelik, kullanıcı adı **veya** e-posta ile giriş, "Beni Hatırla"
- 3 hatalı girişte hesabın 3 dakika kilitlenmesi
- Sınav detayı: kurallar, en iyi skor, önceki denemeler
- Geri sayımlı sınav ekranı, soru paleti ve ilerleme çubuğu
- Cevapların AJAX ile otomatik kaydı; sayfa yenilense de kaldığı yerden devam
- Süre dolunca otomatik gönderim; puanlama ve süre kontrolü sunucuda
- Soru bazlı doğru/yanlış/boş dökümlü sonuç sayfası
- Profil ve fotoğraf güncelleme, parola değiştirme, sınav geçmişi

### Yönetim paneli (yalnızca Admin rolü)

- Dashboard: sayaçlar, kategori bazlı soru dağılımı grafiği, son sınavlar
- SignalR ile canlı sayaçlar, aktivite listesi, çevrimiçi kullanıcı/admin sayısı
- Kategori yönetimi: renk ve ikon seçimi, canlı önizleme
- Sınav yönetimi: ekleme, düzenleme, silme, tek tıkla yayınlama, sorularıyla kopyalama
- Soru bankası: görselli soru, AJAX arama/filtreleme, önizleme penceresi
- Sınav sonuçları: sınav bazlı özet; öğrenci, sınav ve duruma göre filtre
- Rol ekleme/düzenleme/silme, kullanıcıya rol atama, kilitli hesabı açma
- `Admin` ve `User` rolleri ile son Admin'in yetkisi korumalıdır

## İş paketi → dosya eşlemesi

| İş paketi | Dosyalar |
|---|---|
| Modeller ve Code-First veritabanı | `Models/`, `Models/AppDbContext.cs`, `Migrations/` |
| Başlangıç verileri | `Models/SeedData.cs` |
| Repository katmanı | `Repositories/` |
| ViewModel ve eşleme | `ViewModels/`, `Mapping/MapProfile.cs` |
| Genel arayüz | `Controllers/HomeController.cs`, `QuizController.cs`, `ProfileController.cs`, `Views/Home`, `Views/Quiz`, `Views/Profile`, `Views/Shared/_PublicLayout.cshtml` |
| Admin arayüzü | `Controllers/AdminController.cs`, `CategoryController.cs`, `ExamController.cs`, `QuestionController.cs`, ilgili `Views/` klasörleri, `Views/Shared/_AdminLayout.cshtml` |
| Identity ve cookie oturumu | `Program.cs`, `Models/AppUser.cs`, `Models/AppRole.cs`, `Services/AppClaimsPrincipalFactory.cs`, `Localisation/ErrorDescription.cs` |
| Rol yönetimi | `Controllers/RoleController.cs`, `Models/RoleNames.cs`, `Views/Role` |
| AJAX | `wwwroot/js/admin.js` (silme, yayınlama), `quiz.js` (cevap kaydı), `question-index.js` (arama, önizleme), `Views/Role/Users.cshtml` (kilit açma) |
| SignalR | `Hubs/GeneralHub.cs`, `Services/AdminNotifier.cs`, `wwwroot/js/admin-hub.js`, `hub-public.js` |

## Kurulum

**Gereksinimler:** .NET 7 SDK, SQL Server LocalDB veya SQL Server Express. Arayüz kütüphaneleri CDN'den yüklendiği için internet bağlantısı gerekir.

1. Depoyu klonlayıp proje klasörüne girin.

2. Bağlantı cümlesini kontrol edin (`appsettings.json` → `ConnectionStrings:sqlCon`). Varsayılan ayar **LocalDB**'dir:

   ```json
   "sqlCon": "Server=(localdb)\\MSSQLLocalDB;Database=SinavProDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```

   **SQL Server Express** kullanıyorsanız şununla değiştirin:

   ```json
   "sqlCon": "Server=.\\SQLEXPRESS;Database=SinavProDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```

3. Veritabanını oluşturun. Migration'lar depoda hazırdır, yeniden eklemeniz gerekmez.

   Terminal:

   ```bash
   dotnet tool install --global dotnet-ef --version 7.0.20   # kurulu değilse
   dotnet ef database update
   ```

   veya Visual Studio → Package Manager Console:

   ```powershell
   Update-Database
   ```

4. Uygulamayı çalıştırın:

   ```bash
   dotnet run
   ```

   Adres: <https://localhost:7070>

İlk açılışta roller, test hesapları, 3 kategori, 4 sınav (3 yayında, 1 taslak) ve 20 soru otomatik eklenir.

## Test hesapları

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Admin | `admin` | `Admin123!` |
| Öğrenci (User) | `ogrenci` | `Ogrenci123!` |
