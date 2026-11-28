using Microsoft.EntityFrameworkCore;
using SinavPro.Models;

namespace SinavPro.Repositories
{
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>Tüm soruları bağlı olduğu sınav bilgisi ile getirir.</summary>
        public async Task<List<Question>> GetAllWithExamAsync()
        {
            return await _dbSet
                .Include(q => q.Exam)
                .AsNoTracking()
                .OrderBy(q => q.ExamId)
                .ThenBy(q => q.Id)
                .ToListAsync();
        }

        public async Task<Question?> GetByIdWithExamAsync(int id)
        {
            return await _dbSet
                .Include(q => q.Exam)
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task<List<Question>> GetByExamIdAsync(int examId)
        {
            return await _dbSet
                .Include(q => q.Exam)
                .Where(q => q.ExamId == examId)
                .AsNoTracking()
                .OrderBy(q => q.Id)
                .ToListAsync();
        }
    }
}
