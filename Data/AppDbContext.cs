using ENV_VAR_MINIMALAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ENV_VAR_MINIMALAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
    }
}
