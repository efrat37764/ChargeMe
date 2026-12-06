using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    public class ChargeMeDB: DbContext
    {
        public ChargeMeDB(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ChargingStation> ChargingStations { get; set; }
        public DbSet<ConnectorType> ConnectorTypes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<DeviationReport> DeviationReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChargingStation>().OwnsOne(s => s.Address);
            
            modelBuilder.Entity<ConnectorType>()
                .Property(c => c.PricePerHour)
                .HasPrecision(10, 2);
            
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)        
                .WithMany(u => u.Bookings) 
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeviationReport>()
                .HasOne(r => r.ReportedByUser)
                .WithMany()
                .HasForeignKey(r => r.ReportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
