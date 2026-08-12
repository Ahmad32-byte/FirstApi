using Microsoft.EntityFrameworkCore;
using FirstApi.Domain;
namespace FirstApi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options):base (options)
        { }
        public DbSet<Person>People { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
