using Microsoft.EntityFrameworkCore;
using SinavPro.Models;

namespace SinavPro.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.UserName == userName);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Email == email);
        }

        /// <summary>Kullanıcı adı + hashlenmiş parola ile aktif kullanıcıyı getirir.</summary>
        public async Task<User?> LoginAsync(string userName, string hashedPassword)
        {
            return await _dbSet.FirstOrDefaultAsync(x =>
                x.UserName == userName && x.Password == hashedPassword && x.IsActive);
        }
    }
}
