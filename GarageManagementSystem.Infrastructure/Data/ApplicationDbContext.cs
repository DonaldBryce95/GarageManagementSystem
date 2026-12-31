using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Data
{
  public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
      
    }

    public DbSet<Customer> Customers { get; set; } = null!;

    public DbSet<Booking> Bookings { get; set; } = null!;

    public DbSet<BookingPart> BookingParts { get; set; } = null!;

    public DbSet<Mechanic> Mechanics { get; set; } = null!;

    public DbSet<Part> Parts { get; set; } = null!;

    public DbSet<Vehicle> Vehicles { get; set; } = null!;

    public DbSet<MechanicTask> MechanicTasks { get; set; } = null!;

    public DbSet<ServiceKit> ServiceKits { get; set; } = null!;

    public DbSet<ServiceKitPart> ServiceKitParts { get; set; } = null!;

    public DbSet<OutboxMessage> OutboxMessages { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<Booking>().HasMany(b => b.BookingParts).WithOne(bp => bp.Booking).HasForeignKey(bp => bp.BookingId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Booking>().HasMany(b => b.MechanicTasks).WithOne(mt => mt.Booking).HasForeignKey(mt => mt.BookingId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Customer>().HasMany(c => c.Vehicles).WithOne(v => v.Customer).HasForeignKey(v => v.CustomerId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Mechanic>().HasMany(m => m.Bookings).WithOne(mb => mb.Mechanic).HasForeignKey(mb => mb.MechanicId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Mechanic>().HasMany(m => m.MechanicTasks).WithOne(mt => mt.Mechanic).HasForeignKey(mt => mt.MechanicId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Part>().HasMany(p => p.BookingParts).WithOne(bp => bp.Part).HasForeignKey(bp => bp.PartId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Vehicle>().HasMany(v => v.Bookings).WithOne(vb => vb.Vehicle).HasForeignKey(vb => vb.VehicleId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<ServiceKit>().HasMany(sk => sk.ServiceKitParts).WithOne(skp => skp.ServiceKit).HasForeignKey(skp => skp.ServiceKitId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Part>().HasMany(p => p.ServiceKitParts).WithOne(skp => skp.Part).HasForeignKey(skp => skp.PartId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<BookingPart>().HasKey(bp => new
      {
        bp.BookingId,
        bp.PartId
      });

      modelBuilder.Entity<Booking>().Ignore(b => b.Duration);
      
      modelBuilder.Entity<Booking>().Ignore(b => b.EndDateTime);

      modelBuilder.Entity<MechanicTask>().HasIndex(mt => mt.BookingId).IsUnique();

      modelBuilder.Entity<ApplicationUser>().HasOne<Mechanic>().WithOne().HasForeignKey<ApplicationUser>(a => a.MechanicId).OnDelete(DeleteBehavior.Restrict);
    }
  }
}