using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SearchSystem.Models;

namespace SearchSystem.Data
{
    public class DbInitializer
    {
        public static async Task InitilizeAsync(ArchiveDbContext db)
        {
            await db.Database.MigrateAsync();

            await SeedUsers(db);
        }


        public static async Task SeedUsers(ArchiveDbContext db)
        {
            if (db.Users.Any())
            {
                return;
            }

            var admin = new Users
            {
                FirstName = "Admin",
                MidlleName = "",
                LastName = "",
                Login = "admin",
                Position = "Admin",
                Role = "Admin"
            };

            var hasher = new PasswordHasher<Users>();

            admin.PasswordHash = hasher.HashPassword(admin, "admin123");

            db.Users.Add(admin);

            await db.SaveChangesAsync();
        }
    }
}
