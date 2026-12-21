using Microsoft.EntityFrameworkCore;
using SinavPro.Models;

namespace SinavPro.Repositories
{
    public class ExamAttemptRepository : GenericRepository<ExamAttempt>
    {
        public ExamAttemptRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>Kullanıcının geçmiş denemeleri (en yeni üstte).</summary>
        public async Task<List<ExamAttempt>> GetByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(a => a.Exam).ThenInclude(e => e!.Category)
                .Where(a => a.UserId == userId)
                .AsNoTracking()
                .OrderByDescending(a => a.StartedAt)
                .ToListAsync();
        }

        /// <summary>Sonuç sayfası: deneme + sınav + kullanıcı + cevaplar + sorular.</summary>
        public async Task<ExamAttempt?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Exam).ThenInclude(e => e!.Category)
                .Include(a => a.Answers).ThenInclude(ans => ans.Question)
                .AsSplitQuery()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        /// <summary>Bitmemiş (devam eden) deneme varsa onu döndürür; sayfa yenilenince yeni deneme açılmaz.</summary>
        public async Task<ExamAttempt?> GetInProgressAsync(string userId, int examId)
        {
            return await _dbSet
                .Include(a => a.Answers)
                .FirstOrDefaultAsync(a => a.UserId == userId && a.ExamId == examId && !a.IsCompleted);
        }

        /// <summary>Admin paneli: son denemeler.</summary>
        public async Task<List<ExamAttempt>> GetRecentAsync(int count)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Exam)
                .Where(a => a.IsCompleted)
                .AsNoTracking()
                .OrderByDescending(a => a.FinishedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<ExamAttempt>> GetByExamIdAsync(int examId)
        {
            return await _dbSet
                .Include(a => a.User)
                .Where(a => a.ExamId == examId && a.IsCompleted)
                .AsNoTracking()
                .OrderByDescending(a => a.Score)
                .ThenBy(a => a.FinishedAt)
                .ToListAsync();
        }

        /// <summary>Admin sonuç sayfası: tamamlanan tüm denemeler.</summary>
        public async Task<List<ExamAttempt>> GetAllCompletedAsync()
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Exam).ThenInclude(e => e!.Category)
                .Where(a => a.IsCompleted)
                .AsNoTracking()
                .OrderByDescending(a => a.FinishedAt)
                .ToListAsync();
        }

        public async Task<int> CountCompletedAsync() => await _dbSet.CountAsync(a => a.IsCompleted);

        public async Task<int> CountPassedAsync() => await _dbSet.CountAsync(a => a.IsCompleted && a.IsPassed);

        /// <summary>Sınav silinmeden önce çağrılır (Exam -> Attempt ilişkisi Restrict). Cevaplar cascade silinir.</summary>
        public async Task DeleteByExamIdAsync(int examId)
        {
            var attempts = await _dbSet.Where(a => a.ExamId == examId).ToListAsync();
            if (attempts.Count == 0) return;
            _dbSet.RemoveRange(attempts);
            await _context.SaveChangesAsync();
        }

        /// <summary>Kategori silinmeden önce çağrılır: kategorideki tüm sınavların denemelerini temizler.</summary>
        public async Task DeleteByCategoryIdAsync(int categoryId)
        {
            var attempts = await _dbSet.Where(a => a.Exam!.CategoryId == categoryId).ToListAsync();
            if (attempts.Count == 0) return;
            _dbSet.RemoveRange(attempts);
            await _context.SaveChangesAsync();
        }
    }
}
