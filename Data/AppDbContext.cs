using Microsoft.EntityFrameworkCore;
using ProContacts.Models;

namespace ProContacts.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Professional> Professional { get; set; }
        public DbSet<Profession> Profession { get; set; }
        public DbSet<Gender> Gender { get; set; }

    }
}
