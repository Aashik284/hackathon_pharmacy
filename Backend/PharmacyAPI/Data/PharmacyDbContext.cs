using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Models;

namespace PharmacyAPI.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }

    public DbSet<Category>     Categories    { get; set; }
    public DbSet<Medicine>     Medicines     { get; set; }
    public DbSet<Customer>     Customers     { get; set; }
    public DbSet<Order>        Orders        { get; set; }
    public DbSet<OrderItem>    OrderItems    { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Medicine → Category
        modelBuilder.Entity<Medicine>()
            .HasOne(m => m.Category)
            .WithMany(c => c.Medicines)
            .HasForeignKey(m => m.CategoryId);

        // Order → Customer
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

        // OrderItem → Order
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        // OrderItem → Medicine
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Medicine)
            .WithMany()
            .HasForeignKey(oi => oi.MedicineId);

        // Prescription → Customer
        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Customer)
            .WithMany(c => c.Prescriptions)
            .HasForeignKey(p => p.CustomerId);

        // Prescription → Order (optional)
        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Order)
            .WithMany(o => o.Prescriptions)
            .HasForeignKey(p => p.OrderId)
            .IsRequired(false);

        // Decimal precision
        modelBuilder.Entity<Medicine>().Property(m => m.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(10, 2);
        modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(10, 2);
    }
}
