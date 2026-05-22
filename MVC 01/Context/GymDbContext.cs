using Microsoft.EntityFrameworkCore;
using MVC_01.FluentConfigurations;
using MVC_01.Models;

namespace MVC_01.Context
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost; Database=GymDB; Trusted_Connection =true; " +
                "TrustServerCertificate = true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new planConfg());
        }
        public DbSet<MVC_01.Models.Plan> plans { get; set; }
    }
}
