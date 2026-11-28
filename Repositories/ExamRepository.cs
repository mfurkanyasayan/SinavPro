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
    }
}
