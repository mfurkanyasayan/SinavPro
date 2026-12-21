using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SinavPro.Models
{
    /// <summary>
    /// Program açılışında çalışır. İDEMPOTENTTİR: tekrar çalıştırılırsa aynı kayıtları
    /// ikinci kez eklemez (rol / kullanıcı / kategori / sınav / soru önce aranır).
    /// </summary>
    public static class SeedData
    {
        public const string AdminUserName = "admin";
        public const string AdminPassword = "Admin123!";
        public const string StudentUserName = "ogrenci";
        public const string StudentPassword = "Ogrenci123!";

        public static async Task InitializeAsync(IServiceProvider services, ILogger logger)
        {
            var db = services.GetRequiredService<AppDbContext>();

            // Migration henüz oluşturulmadıysa uygulamayı çökertmeden net bir uyarı ver.
            if (!db.Database.GetMigrations().Any())
            {
                logger.LogWarning(
                    "UYARI: Projede hiç Migration yok, başlangıç verileri (seed) eklenmedi. " +
                    "Package Manager Console'da sırasıyla şunları çalıştırın: Add-Migration Ilk  →  Update-Database  → uygulamayı yeniden başlatın.");
                return;
            }

            // Bekleyen migration varsa uygular, yoksa hiçbir şey yapmaz.
            await db.Database.MigrateAsync();

            await SeedRolesAndUsersAsync(services);
            await SeedExamsAsync(db);
        }

        // ---------------------------------------------------------------- Roller + Kullanıcılar
        private static async Task SeedRolesAndUsersAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();

            foreach (var roleName in new[] { RoleNames.Admin, RoleNames.User })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await EnsureSucceeded(await roleManager.CreateAsync(new AppRole { Name = roleName }), $"Rol: {roleName}");
            }

            await EnsureUserAsync(userManager, AdminUserName, "admin@sinavpro.com", "Sistem Yöneticisi", AdminPassword, RoleNames.Admin);
            await EnsureUserAsync(userManager, StudentUserName, "ogrenci@sinavpro.com", "Örnek Öğrenci", StudentPassword, RoleNames.User);
        }

        private static async Task EnsureUserAsync(UserManager<AppUser> userManager, string userName, string email,
            string fullName, string password, string role)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName,
                    PhotoUrl = "no-img.png",
                    Created = DateTime.Now
                };
                await EnsureSucceeded(await userManager.CreateAsync(user, password), $"Kullanıcı: {userName}");
            }

            if (!await userManager.IsInRoleAsync(user, role))
                await EnsureSucceeded(await userManager.AddToRoleAsync(user, role), $"Rol atama: {userName} -> {role}");
        }

        private static Task EnsureSucceeded(IdentityResult result, string what)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Seed başarısız ({what}): {string.Join(" | ", result.Errors.Select(e => e.Description))}");
            return Task.CompletedTask;
        }

        // ---------------------------------------------------------------- Kategori / Sınav / Soru
        private static async Task SeedExamsAsync(AppDbContext db)
        {
            var now = DateTime.Now;

            // ----- 3 kategori -----
            var categoryDefs = new[]
            {
                new Category { Name = "Yazılım Geliştirme", Description = "C#, ASP.NET Core, veritabanı ve yazılım mühendisliği sınavları.", ColorCode = "#4e73df", IconClass = "fas fa-code" },
                new Category { Name = "Matematik", Description = "Temel matematik, geometri ve analitik düşünme sınavları.", ColorCode = "#1cc88a", IconClass = "fas fa-square-root-alt" },
                new Category { Name = "Genel Kültür", Description = "Tarih, coğrafya, bilim ve güncel bilgi sınavları.", ColorCode = "#f6c23e", IconClass = "fas fa-globe-europe" }
            };

            var categories = new Dictionary<string, Category>();
            foreach (var def in categoryDefs)
            {
                var cat = await db.Categories.FirstOrDefaultAsync(c => c.Name == def.Name);
                if (cat == null)
                {
                    def.IsActive = true; def.Created = now; def.Updated = now;
                    db.Categories.Add(def);
                    cat = def;
                }
                categories[def.Name] = cat;
            }
            await db.SaveChangesAsync();

            // ----- 3 yayında + 1 taslak sınav, her birinde 5 soru (5 x 20 = 100 puan) -----
            var examDefs = new List<(string Category, Exam Exam, (string Text, string A, string B, string C, string D, string Correct)[] Questions)>
            {
                ("Yazılım Geliştirme",
                    new Exam { Title = "C# ve ASP.NET Core Temelleri", Description = "C# dili ve ASP.NET Core MVC mimarisine giriş seviyesi sınav.", DurationMinutes = 20, PassingScore = 60, Difficulty = "Kolay", IsPublished = true },
                    new[]
                    {
                        ("C# dilinde tam sayı değerleri tutmak için aşağıdaki veri tiplerinden hangisi kullanılır?", "string", "int", "bool", "char", "B"),
                        ("MVC mimari desenindeki \"M\" harfi neyi ifade eder?", "Model", "Method", "Module", "Middleware", "A"),
                        ("Entity Framework Core'da veritabanı şemasındaki değişiklikleri kod ile yönetmek için ne kullanılır?", "Session", "Cookie", "Migration", "Routing", "C"),
                        ("ASP.NET Core'da bağımlılıkları servis olarak kaydetmek için hangi dosya kullanılır?", "Program.cs", "site.css", "_Layout.cshtml", "launchSettings.json", "A"),
                        ("Razor görünümlerinde (View) sunucu tarafı C# kodu yazmak için hangi karakter kullanılır?", "#", "$", "@", "%", "C")
                    }),

                ("Matematik",
                    new Exam { Title = "Temel Matematik Denemesi", Description = "Dört işlem ve temel geometri bilgisini ölçen deneme sınavı.", DurationMinutes = 15, PassingScore = 50, Difficulty = "Orta", IsPublished = true },
                    new[]
                    {
                        ("12 x 8 işleminin sonucu kaçtır?", "86", "96", "106", "108", "B"),
                        ("Bir üçgenin iç açıları toplamı kaç derecedir?", "90", "120", "180", "360", "C"),
                        ("144 sayısının karekökü kaçtır?", "10", "11", "12", "14", "C"),
                        ("Kenar uzunluğu 5 cm olan bir karenin alanı kaç cm²'dir?", "10", "20", "25", "50", "C"),
                        ("3x + 5 = 20 denkleminde x kaçtır?", "3", "5", "7", "15", "B")
                    }),

                ("Genel Kültür",
                    new Exam { Title = "Genel Kültür Karması", Description = "Tarih, coğrafya ve bilimden karışık genel kültür soruları.", DurationMinutes = 15, PassingScore = 50, Difficulty = "Orta", IsPublished = true },
                    new[]
                    {
                        ("Türkiye'nin başkenti neresidir?", "İstanbul", "Ankara", "İzmir", "Bursa", "B"),
                        ("Su hangi kimyasal formülle gösterilir?", "CO2", "O2", "H2O", "NaCl", "C"),
                        ("Dünya'ya en yakın yıldız hangisidir?", "Güneş", "Sirius", "Vega", "Kutup Yıldızı", "A"),
                        ("Türkiye Cumhuriyeti hangi yıl ilan edilmiştir?", "1920", "1923", "1938", "1950", "B"),
                        ("Aşağıdakilerden hangisi bir kıta değildir?", "Asya", "Avrupa", "Grönland", "Afrika", "C")
                    }),

                ("Yazılım Geliştirme",
                    new Exam { Title = "SQL ve Veritabanı Tasarımı (Taslak)", Description = "İlişkisel veritabanı ve SQL sorguları üzerine ileri seviye sınav. Henüz yayında değil.", DurationMinutes = 25, PassingScore = 70, Difficulty = "Zor", IsPublished = false },
                    new[]
                    {
                        ("Bir tablodan tüm kayıtları getirmek için hangi SQL komutu kullanılır?", "GET * FROM", "SELECT * FROM", "OPEN * FROM", "READ * FROM", "B"),
                        ("Tablolar arasında ilişki kurmak için kullanılan anahtar hangisidir?", "Primary Key", "Foreign Key", "Index Key", "Unique Key", "B"),
                        ("İki tabloyu ortak alan üzerinden birleştirmek için hangi komut kullanılır?", "MERGE", "UNION ALL", "JOIN", "GROUP", "C"),
                        ("Veri tekrarını azaltmak için tabloların düzenlenmesi işlemine ne denir?", "Normalizasyon", "Replikasyon", "Indexleme", "Kodlama", "A"),
                        ("Bir sütundaki kayıtları gruplayıp toplam almak için hangi ifade kullanılır?", "ORDER BY", "GROUP BY", "WHERE", "HAVING TOP", "B")
                    })
            };

            foreach (var (categoryName, examDef, questions) in examDefs)
            {
                var exam = await db.Exams.FirstOrDefaultAsync(e => e.Title == examDef.Title);
                if (exam == null)
                {
                    examDef.CategoryId = categories[categoryName].Id;
                    examDef.IsActive = true; examDef.Created = now; examDef.Updated = now;
                    db.Exams.Add(examDef);
                    await db.SaveChangesAsync();
                    exam = examDef;
                }

                foreach (var q in questions)
                {
                    var exists = await db.Questions.AnyAsync(x => x.ExamId == exam.Id && x.Text == q.Text);
                    if (exists) continue;

                    db.Questions.Add(new Question
                    {
                        ExamId = exam.Id,
                        Text = q.Text,
                        OptionA = q.A, OptionB = q.B, OptionC = q.C, OptionD = q.D,
                        CorrectOption = q.Correct,
                        Points = 20,
                        IsActive = true, Created = now, Updated = now
                    });
                }
                await db.SaveChangesAsync();
            }
        }
    }
}
