using Microsoft.EntityFrameworkCore;
using Concessionaria.Domain.Entities;


namespace Concessionaria.Infrastructure.Data
{
    public class ConcessionariaDbContext : DbContext
    {
        public ConcessionariaDbContext(DbContextOptions<ConcessionariaDbContext> options) : base(options) { }


        public DbSet<Vehicle> Vehicles { get; set; } = null!;
        public DbSet<Brand> Brands { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Toyota" },
            new Brand { Id = 2, Name = "Ford" }
            );
        }
    }
}