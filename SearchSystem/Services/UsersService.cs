using SearchSystem.Data;
using SearchSystem.Services.Interfaces;
using SearchSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using SearchSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace SearchSystem.Services
{
    public class UsersService : IUsersService
    {
        private readonly ArchiveDbContext _dbContext;
        public UsersService(ArchiveDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<UsersListItemViewModel>> GetAllAsync()
        {
            var users = await _dbContext.Users
            .OrderBy(x => x.LastName)
            .Select(x => new UsersListItemViewModel
            {
                Id = x.Id,
                Login = x.Login,
                LastName = x.LastName,
                FirstName = x.FirstName,
                MidlleName = x.MidlleName,
                Position = x.Position,
                Role = x.Role
            })
            .ToListAsync();

            return users;
        }
        public  Task<CreateUserViewModel?> GetCreateModelAsync()
        {
            throw new NotImplementedException();
        }

        public async Task CreateAsync(CreateUserViewModel model)
        {
            
            if (await _dbContext.Users.AnyAsync(x => x.Login == model.Login))
            {
                throw new Exception("Пользователь уже существует");
            }

            var user = new Users
            {
                Login = model.Login,
                LastName = model.LastName,
                FirstName = model.FirstName,
                MidlleName = model.MidlleName,
                Position = model.Position,
                Role = model.Role
            };

            var hasher = new PasswordHasher<Users>();

            user.PasswordHash = hasher.HashPassword(user, model.Password);

            _dbContext.Users.Add(user);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<EditUserViewModel?> GetByIdAsync(int id)
        {
            return await _dbContext.Users.AsNoTracking().Where(x => x.Id == id)
                .Select(m => new EditUserViewModel
                {
                    Id = m.Id,
                    Login = m.Login,
                    LastName = m.LastName,
                    FirstName = m.FirstName,
                    MidlleName = m.MidlleName,
                    Position = m.Position,
                    Role = m.Role
                }).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(EditUserViewModel model)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == model.Id);

            if (user == null)
                throw new Exception("Пользователь не найден");

            if (await _dbContext.Users.AnyAsync(x => x.Login == model.Login && x.Id != model.Id))
            {
                throw new Exception("Такой пользователь уже есть");
            }

            user.Login = model.Login;
            user.LastName = model.LastName;
            user.FirstName = model.FirstName;
            user.MidlleName = model.MidlleName;
            user.Position = model.Position;
            user.Role = model.Role;

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var hasher = new PasswordHasher<Users>();

                user.PasswordHash = hasher.HashPassword(user, model.NewPassword);
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, int currentUserId)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (user == null) throw new Exception("Пользователь не найден");

            if (id == currentUserId) throw new Exception("Нельзя удалить самого себя");

            if (user.Role == "Admin")
            {
                if ((await _dbContext.Users.CountAsync(x => x.Role == "Admin")) <= 1)
                {
                    throw new Exception("Нельзя удалить последнего администратора");
                }
            }

            _dbContext.Users.Remove(user);

            await _dbContext.SaveChangesAsync();
        }
    }
}
