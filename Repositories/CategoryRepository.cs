using Microsoft.EntityFrameworkCore;
using SinavPro.Models;

namespace SinavPro.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>Tüm kategorileri sınavlarıyla birlikte getirir.</summary>
        public async Task<List<Category>> GetAllWithExamsAsync()
        {
            return await _dbSet
                .Include(c => c.Exams)
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdWithExamsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Exams)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Category>> GetActiveAsync()
        {
            return await _dbSet
                .Where(c => c.IsActive)
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
