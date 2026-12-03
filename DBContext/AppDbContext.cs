using Microsoft.EntityFrameworkCore;
using studio_portal_apis.Infrastructure.Entities;

namespace studio_portal_apis.DBContext
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
