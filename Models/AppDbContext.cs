using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SinavPro.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }
        public DbSet<UserAnswer> UserAnswers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tablolarını (AspNetUsers, AspNetRoles...) kurar
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>(b =>
            {
                b.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                b.Property(x => x.PhotoUrl).HasMaxLength(200);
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

                // Kategori silinirse sınavlar da silinir (tek yönlü zincir, güvenli)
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

            // ---------- Final: sınav çözme ----------
            // "Multiple cascade paths" hatasını önlemek için UserAnswer'a giden
            // yollardan yalnızca biri (ExamAttempt -> UserAnswer) Cascade bırakıldı.
            modelBuilder.Entity<ExamAttempt>(b =>
            {
                b.HasOne(x => x.User)
                 .WithMany(u => u.ExamAttempts)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Cascade);      // kullanıcı silinince denemeleri de silinir

                b.HasOne(x => x.Exam)
                 .WithMany(e => e.Attempts)
                 .HasForeignKey(x => x.ExamId)
                 .OnDelete(DeleteBehavior.Restrict);     // denemesi olan sınav sessizce silinmez

                b.HasIndex(x => new { x.UserId, x.ExamId });
            });

            modelBuilder.Entity<UserAnswer>(b =>
            {
                b.Property(x => x.SelectedOption).HasMaxLength(1);

                b.HasOne(x => x.ExamAttempt)
                 .WithMany(a => a.Answers)
                 .HasForeignKey(x => x.ExamAttemptId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.Question)
                 .WithMany(q => q.UserAnswers)
                 .HasForeignKey(x => x.QuestionId)
                 .OnDelete(DeleteBehavior.NoAction);     // ikinci cascade yolunu kapatır

                b.HasIndex(x => new { x.ExamAttemptId, x.QuestionId }).IsUnique();
            });
        }
    }
}
