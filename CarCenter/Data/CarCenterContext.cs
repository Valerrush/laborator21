using Microsoft.EntityFrameworkCore;
using CarCenter.Models;

namespace CarCenter.Data
{
 public class CarCenterContext : DbContext
 {
 public CarCenterContext(DbContextOptions<CarCenterContext> options) : base(options)
 {
 }

 public DbSet<Automobil> Automobile { get; set; } = null!;
 public DbSet<Producator> Producatori { get; set; } = null!;

 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
 modelBuilder.Entity<Producator>().HasKey(p => p.CodProducator);
 modelBuilder.Entity<Automobil>().HasKey(a => a.CodAutomobil);

 modelBuilder.Entity<Producator>()
 .HasMany(p => p.Automobile)
 .WithOne(a => a.Producator)
 .HasForeignKey(a => a.CodProducator)
 .OnDelete(DeleteBehavior.Cascade);
 }
 }
}
