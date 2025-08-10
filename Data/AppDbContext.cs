using Microsoft.EntityFrameworkCore;
using DeviceManagerAPI.Models;

namespace DeviceManagerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Device> Devices { get; set; }
        public DbSet<DeviceHistoryRecord> DeviceHistory { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Device>().HasData(
                new Device
                {
                    Id = 1,
                    Name = "Microscope A",
                    Type = "Microscope",
                    Status = "Active",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 01, 10, 00, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 2,
                    Name = "Sensor X",
                    Type = "Sensor",
                    Status = "Offline",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 02, 14, 30, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 3,
                    Name = "Camera Z",
                    Type = "Camera",
                    Status = "Active",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 03, 11, 45, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 4,
                    Name = "Thermometer B",
                    Type = "Thermometer",
                    Status = "Active",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 04, 9, 15, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 5,
                    Name = "Pump C",
                    Type = "Pump",
                    Status = "Offline",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 05, 16, 50, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 6,
                    Name = "Pressure Sensor Y",
                    Type = "Sensor",
                    Status = "Active",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 06, 13, 20, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 7,
                    Name = "Valve V",
                    Type = "Valve",
                    Status = "Inactive",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 07, 10, 00, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 8,
                    Name = "Spectrometer",
                    Type = "Spectrometer",
                    Status = "Active",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 08, 15, 45, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 9,
                    Name = "Humidity Sensor",
                    Type = "Sensor",
                    Status = "Offline",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 09, 8, 30, 00), DateTimeKind.Utc)
                },
                new Device
                {
                    Id = 10,
                    Name = "Light Meter",
                    Type = "Meter",
                    Status = "Active",
                    LastUpdated = DateTime.SpecifyKind(new DateTime(2025, 08, 10, 12, 10, 00), DateTimeKind.Utc)
                }
            );
        }
    }
}