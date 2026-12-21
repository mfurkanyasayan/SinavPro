using Microsoft.EntityFrameworkCore;
using SinavPro.Models;

namespace SinavPro.Repositories
{
    public class ExamRepository : GenericRepository<Exam>
    {
        public ExamRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>Tüm sınavları kategorisi ve soruları ile getirir.</summary>
        public async Task<List<Exam>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.Questions)
                .AsNoTracking()
                .OrderByDescending(e => e.Created)
                .ToListAsync();
        }

        public async Task<Exam?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.Questions)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<Exam>> GetByCategoryIdAsync(int categoryId)
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.Questions)
                .Where(e => e.CategoryId == categoryId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Exam>> GetRecentAsync(int count)
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.Questions)
                .AsNoTracking()
                .OrderByDescending(e => e.Created)
                .Take(count)
                .ToListAsync();
        }

        /// <summary>Yayındaki sınavlar (genel arayüz). Kategori ve arama metnine göre filtrelenebilir.</summary>
        public async Task<List<Exam>> GetPublishedAsync(int? categoryId = null, string? search = null)
        {
            var query = _dbSet
                .Include(e => e.Category)
                .Include(e => e.Questions)
                .Where(e => e.IsPublished && e.IsActive);

            if (categoryId.HasValue)
                query = query.Where(e => e.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Title.Contains(search) || e.Description.Contains(search));

            return await query.AsNoTracking().OrderByDescending(e => e.Created).ToListAsync();
        }

        /// <summary>Çözme ekranı için: yayındaki sınav + aktif soruları.</summary>
        public async Task<Exam?> GetPublishedByIdWithQuestionsAsync(int id)
        {
            return await _dbSet
                .Include(e => e.Category)
                .Include(e => e.Questions.Where(q => q.IsActive))
                .FirstOrDefaultAsync(e => e.Id == id && e.IsPublished && e.IsActive);
        }

        public async Task<bool> HasAttemptsAsync(int examId)
        {
            return await _context.ExamAttempts.AnyAsync(a => a.ExamId == examId);
        }
    }
}
