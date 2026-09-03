using Microsoft.EntityFrameworkCore;
using SearchSystem.Models;
using SearchSystem.Data;
using SearchSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace SearchSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly ArchiveDbContext _dbContext;

        public AuthService(ArchiveDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Users?> LoginAsync(string login, string password)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Login == login);
            
            if (user == null)
            {
                return null;
            }


            var hasher = new PasswordHasher<Users>();

            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }
            else { return user; }
        }
    }
}
