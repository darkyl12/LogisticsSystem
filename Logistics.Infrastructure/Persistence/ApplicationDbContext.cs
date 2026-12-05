using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Logistics.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Logistics.Infrastructure.Identity;

namespace Logistics.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Shipment> Shipments { get; set; }

        public DbSet<ShipmentItem> ShipmentItems { get; set; }

        public DbSet<Driver> Drivers { get; set; }

        public DbSet<Vehicle> Vehicles { get; set; }

        public DbSet<DeliveryAssignment> DeliveryAssignments { get; set; }

        public DbSet<TrackingHistory> TrackingHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Customer - Shipment (One to Many)
            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.Customer)
                .WithMany(c => c.Shipments)
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Shipment - ShipmentItem (One to Many)
            modelBuilder.Entity<ShipmentItem>()
                .HasOne(i => i.Shipment)
                .WithMany(s => s.Items)
                .HasForeignKey(i => i.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Shipment - DeliveryAssignment (One to Many)
            modelBuilder.Entity<DeliveryAssignment>()
                .HasOne(a => a.Shipment)
                .WithMany(s => s.Assignments)
                .HasForeignKey(a => a.ShipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Driver - DeliveryAssignment (One to Many)
            modelBuilder.Entity<DeliveryAssignment>()
                .HasOne(a => a.Driver)
                .WithMany(d => d.Assignments)
                .HasForeignKey(a => a.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Vehicle - DeliveryAssignment (One to Many)
            modelBuilder.Entity<DeliveryAssignment>()
                .HasOne(a => a.Vehicle)
                .WithMany(v => v.Assignments)
                .HasForeignKey(a => a.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Shipment - TrackingHistory (One to Many)
            modelBuilder.Entity<TrackingHistory>()
                .HasOne(t => t.Shipment)
                .WithMany(s => s.TrackingHistories)
                .HasForeignKey(t => t.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal precision
            modelBuilder.Entity<Shipment>()
                .Property(s => s.DeliveryCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Shipment>()
                .Property(s => s.TotalWeight)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ShipmentItem>()
                .Property(i => i.UnitWeight)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Vehicle>()
                .Property(v => v.MaxLoadWeight)
                .HasPrecision(18, 2);

            // Unique values
            modelBuilder.Entity<Shipment>()
                .HasIndex(s => s.TrackingNumber)
                .IsUnique();

            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.PlateNumber)
                .IsUnique();
        }

    }
}
