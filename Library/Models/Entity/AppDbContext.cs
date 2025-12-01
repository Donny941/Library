using Microsoft.EntityFrameworkCore;

namespace Library.Models.Entity
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option)
            : base(option)
        {
        }

        public DbSet<Book> Books { get; set; }

    }
}
