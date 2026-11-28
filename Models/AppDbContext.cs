using Microsoft.EntityFrameworkCore;
using SinavPro.Helpers;

namespace SinavPro.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Kolon kuralları ----------
            modelBuilder.Entity<User>(b =>
            {
                b.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                b.Property(x => x.UserName).IsRequired().HasMaxLength(50);
                b.Property(x => x.Email).IsRequired().HasMaxLength(100);
                b.Property(x => x.Password).IsRequired().HasMaxLength(100);
                b.Property(x => x.PhotoUrl).HasMaxLength(200);
                b.Property(x => x.Role).IsRequired().HasMaxLength(20);
                b.HasIndex(x => x.UserName).IsUnique();
                b.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<Category>(b =>
            {
                b.Property(x => x.Name).IsRequired().HasMaxLength(100);
                b.Property(x => x.Description).HasMaxLength(500);
                b.Property(x => x.ColorCode).HasMaxLength(7);
                b.Property(x => x.IconClass).HasMaxLength(60);
            });

            modelBuilder.Entity<Exam>(b =>
            {
                b.Property(x => x.Title).IsRequired().HasMaxLength(150);
                b.Property(x => x.Description).HasMaxLength(1000);
                b.Property(x => x.Difficulty).IsRequired().HasMaxLength(10);

                b.HasOne(x => x.Category)
                 .WithMany(c => c.Exams)
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Question>(b =>
            {
                b.Property(x => x.Text).IsRequired().HasMaxLength(1000);
                b.Property(x => x.ImageUrl).HasMaxLength(200);
                b.Property(x => x.OptionA).IsRequired().HasMaxLength(300);
                b.Property(x => x.OptionB).IsRequired().HasMaxLength(300);
                b.Property(x => x.OptionC).IsRequired().HasMaxLength(300);
                b.Property(x => x.OptionD).IsRequired().HasMaxLength(300);
                b.Property(x => x.CorrectOption).IsRequired().HasMaxLength(1);

                b.HasOne(x => x.Exam)
                 .WithMany(e => e.Questions)
                 .HasForeignKey(x => x.ExamId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Seed Data ----------
            var seedDate = new DateTime(2026, 11, 1, 9, 0, 0);

            // 1 adet Admin (admin / 123456 -> MD5 + Salt)
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                FullName = "Sistem Yöneticisi",
                UserName = "admin",
                Email = "admin@sinavpro.com",
                Password = PasswordHelper.MD5Hash("123456"),
                PhotoUrl = "no-img.png",
                Role = AppRoles.Admin,
                IsActive = true,
                Created = seedDate,
                Updated = seedDate
            });

            // 3 kategori
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1, Name = "Yazılım Geliştirme",
                    Description = "C#, ASP.NET Core, veritabanı ve yazılım mühendisliği sınavları.",
                    ColorCode = "#4e73df", IconClass = "fas fa-code",
                    IsActive = true, Created = seedDate, Updated = seedDate
                },
                new Category
                {
                    Id = 2, Name = "Matematik",
                    Description = "Temel matematik, geometri ve analitik düşünme sınavları.",
                    ColorCode = "#1cc88a", IconClass = "fas fa-square-root-alt",
                    IsActive = true, Created = seedDate, Updated = seedDate
                },
                new Category
                {
                    Id = 3, Name = "Genel Kültür",
                    Description = "Tarih, coğrafya, bilim ve güncel bilgi sınavları.",
                    ColorCode = "#f6c23e", IconClass = "fas fa-globe-europe",
                    IsActive = true, Created = seedDate, Updated = seedDate
                });

            // 2 sınav
            modelBuilder.Entity<Exam>().HasData(
                new Exam
                {
                    Id = 1, Title = "C# ve ASP.NET Core Temelleri",
                    Description = "C# dili ve ASP.NET Core MVC mimarisine giriş seviyesi sınav.",
                    DurationMinutes = 20, PassingScore = 60, Difficulty = "Kolay",
                    IsPublished = true, CategoryId = 1,
                    IsActive = true, Created = seedDate, Updated = seedDate
                },
                new Exam
                {
                    Id = 2, Title = "Temel Matematik Denemesi",
                    Description = "Dört işlem ve temel geometri bilgisini ölçen deneme sınavı.",
                    DurationMinutes = 15, PassingScore = 50, Difficulty = "Orta",
                    IsPublished = true, CategoryId = 2,
                    IsActive = true, Created = seedDate, Updated = seedDate
                });

            // 5 soru
            modelBuilder.Entity<Question>().HasData(
                new Question
                {
                    Id = 1, ExamId = 1,
                    Text = "C# dilinde tam sayı değerleri tutmak için aşağıdaki veri tiplerinden hangisi kullanılır?",
                    OptionA = "string", OptionB = "int", OptionC = "bool", OptionD = "char",
                    CorrectOption = "B", Points = 20,
                    IsActive = true, Created = seedDate, Updated = seedDate
                },
                new Question
                {
                    Id = 2, ExamId = 1,
                    Text = "MVC mimari desenindeki \"M\" harfi neyi ifade eder?",
                    OptionA = "Model", OptionB = "Method", OptionC = "Module", OptionD = "Middleware",
                    CorrectOption = "A", Points = 20,
                    IsActive = true, Created = seedDate, Updated = seedDate
                },
                new Question
                {
                    Id = 3, ExamId = 1,
                    Text = "Entity Framework Core'da veritabanı şemasındaki değişiklikleri kod ile yönetmek için ne kullanılır?",
                    OptionA = "Session", OptionB = "Cookie", OptionC = "Migration", OptionD = "Routing",
                    CorrectOption = "C", Points = 20,
                    IsActive = true, Created = seedDate, Updated = seedDate
                },
                new Question
                {
                    Id = 4, ExamId = 2,
                    Text = "12 x 8 işleminin sonucu kaçtır?",
                    OptionA = "86", OptionB = "96", OptionC = "106", OptionD = "108",
                    CorrectOption = "B", Points = 25,
                    IsActive = true, Created = seedDate, Updated = seedDate
                },
                new Question
                {
                    Id = 5, ExamId = 2,
                    Text = "Bir üçgenin iç açıları toplamı kaç derecedir?",
                    OptionA = "90", OptionB = "120", OptionC = "180", OptionD = "360",
                    CorrectOption = "C", Points = 25,
                    IsActive = true, Created = seedDate, Updated = seedDate
                });
        }
    }
}
