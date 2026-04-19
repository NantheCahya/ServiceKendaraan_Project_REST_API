using Microsoft.EntityFrameworkCore;
using ServiceKendaraan.Models;

namespace ServiceKendaraan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Service> Services { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>().ToTable("customers");
            modelBuilder.Entity<Vehicle>().ToTable("vehicles");
            modelBuilder.Entity<Service>().ToTable("services");

            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.CustomerId);

            modelBuilder.Entity<Service>()
                .HasIndex(s => s.VehicleId);
        }
    }
}