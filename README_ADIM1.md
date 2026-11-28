# SınavPro - Adım 1 (Veritabanı + Repository + Cookie Auth altyapısı)

## Çalıştırma
1. Visual Studio 2022'de `SinavPro.csproj` dosyasını açın.
2. Bağlantı cümlesi: `appsettings.json` içinde `DefaultConnection` (LocalDB) ve `SqlExpressConnection` var.
   SQL Express kullanacaksanız `Program.cs` içinde `GetConnectionString("SqlExpressConnection")` yazın.
3. Package Manager Console:
   ```
   Add-Migration Ilk
   Update-Database
   ```
   (Program.cs açılışta `Database.Migrate()` çağırdığı için migration eklendikten sonra proje ilk çalıştırmada tabloları + seed verisini kendisi oluşturur.)

## Seed
- Admin: `admin` / `123456` (MD5 + Salt, `Helpers/PasswordHelper.cs`)
- 3 kategori, 2 sınav, 5 soru

## Not
Controller/View'lar 2. adımda eklenecek. Giriş yolu `/Home/Login`, yetkisiz erişim `/Home/AccessDenied`.
