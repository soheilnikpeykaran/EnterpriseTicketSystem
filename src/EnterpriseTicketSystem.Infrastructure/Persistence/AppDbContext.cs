using EnterpriseTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseTicketSystem.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        // Constructor که options رو به DbContext پاس میده
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet ها
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;
    }
}
