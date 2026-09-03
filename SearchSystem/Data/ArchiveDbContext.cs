using Microsoft.EntityFrameworkCore;
using SearchSystem.Models;

namespace SearchSystem.Data
{
    public class ArchiveDbContext : DbContext
    {
        public ArchiveDbContext(DbContextOptions<ArchiveDbContext> options) : base(options) { }
        public DbSet<Users> Users => Set<Users>();
        public DbSet<Documents> Documents => Set<Documents>();
        public DbSet<Location> Locations => Set<Location>();
    }
}
