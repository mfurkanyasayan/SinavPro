# SınavPro - Online Sınav Portalı (Vize Sürümü)

ASP.NET Core MVC (.NET 8) · EF Core Code-First · Repository Deseni · Cookie Auth · Bootstrap 5 · AJAX

## Çalıştırma
1. `SinavPro.csproj` dosyasını Visual Studio 2022'de açın.
2. (SQL Express kullanacaksanız) `Program.cs` içinde `GetConnectionString("DefaultConnection")` → `"SqlExpressConnection"` yapın.
3. Package Manager Console:
   ```
   Add-Migration Ilk
   Update-Database
   ```
   (Program.cs açılışta `Database.Migrate()` çağırır; migration eklendikten sonra seed verisi otomatik gelir.)
4. F5 → `/Home/Login` → **admin / 123456**

## Vize iş paketleri → karşılığı
| İş paketi | Dosya |
|---|---|
| Veritabanı, Model/ViewModel, Migration | `Models/`, `ViewModels/` |
| Repository | `Repositories/` |
| Admin panel + sayfalar | `Controllers/`, `Views/` |
| Cookie giriş + yetkilendirme | `HomeController`, `Program.cs`, `[Authorize(Roles="Admin")]` |
| AJAX (en az 1) | Silme (SweetAlert2), Yayına al anahtarı, Soru canlı arama + önizleme modalı |

## Üyelik + Genel Arayüz
- `/Home/Register` (rol: User), `/Home/Index` vitrin (yayındaki sınavlar), girişte role göre yönlendirme

## Yaratıcı özellikler
- Sınav Ekle/Düzenle: **canlı sınav kartı önizlemesi**
- Sınav listesi: **tek tıkla yayına al/pasife al** (AJAX), **tek tıkla kopyala** (sorularıyla)
- Kategori: renk paleti + ikon seçici + canlı önizleme
- Soru: görsel yükleme, doğru cevabı kartlardan seçme, **AJAX canlı arama + modal önizleme**
