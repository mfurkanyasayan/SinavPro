using Microsoft.EntityFrameworkCore;
using SinavPro.Models;

namespace SinavPro.Repositories
{
    public class UserAnswerRepository : GenericRepository<UserAnswer>
    {
        public UserAnswerRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<UserAnswer>> GetByAttemptIdAsync(int attemptId)
        {
            return await _dbSet
                .Include(a => a.Question)
                .Where(a => a.ExamAttemptId == attemptId)
                .AsNoTracking()
                .OrderBy(a => a.QuestionId)
                .ToListAsync();
        }

        /// <summary>Tüm cevapları tek SaveChanges ile kaydeder.</summary>
        public async Task AddRangeAsync(IEnumerable<UserAnswer> answers)
        {
            var now = DateTime.Now;
            foreach (var a in answers)
            {
                if (a.Created == default) a.Created = now;
                if (a.Updated == default) a.Updated = now;
            }
            await _dbSet.AddRangeAsync(answers);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasAnswersForQuestionAsync(int questionId)
        {
            return await _dbSet.AnyAsync(a => a.QuestionId == questionId);
        }

        /// <summary>Soru silinmeden önce çağrılır (Question -> UserAnswer ilişkisi NoAction).</summary>
        public async Task DeleteByQuestionIdAsync(int questionId)
        {
            var answers = await _dbSet.Where(a => a.QuestionId == questionId).ToListAsync();
            if (answers.Count == 0) return;
            _dbSet.RemoveRange(answers);
            await _context.SaveChangesAsync();
        }
    }
}
