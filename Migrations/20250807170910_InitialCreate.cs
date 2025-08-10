using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DeviceManagerAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Devices",
                columns: new[] { "Id", "LastUpdated", "Name", "Status", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Microscope A", "Active", "Microscope" },
                    { 2, new DateTime(2025, 8, 2, 14, 30, 0, 0, DateTimeKind.Utc), "Sensor X", "Offline", "Sensor" },
                    { 3, new DateTime(2025, 8, 3, 11, 45, 0, 0, DateTimeKind.Utc), "Camera Z", "Active", "Camera" },
                    { 4, new DateTime(2025, 8, 4, 9, 15, 0, 0, DateTimeKind.Utc), "Thermometer B", "Active", "Thermometer" },
                    { 5, new DateTime(2025, 8, 5, 16, 50, 0, 0, DateTimeKind.Utc), "Pump C", "Offline", "Pump" },
                    { 6, new DateTime(2025, 8, 6, 13, 20, 0, 0, DateTimeKind.Utc), "Pressure Sensor Y", "Active", "Sensor" },
                    { 7, new DateTime(2025, 8, 7, 10, 0, 0, 0, DateTimeKind.Utc), "Valve V", "Inactive", "Valve" },
                    { 8, new DateTime(2025, 8, 8, 15, 45, 0, 0, DateTimeKind.Utc), "Spectrometer", "Active", "Spectrometer" },
                    { 9, new DateTime(2025, 8, 9, 8, 30, 0, 0, DateTimeKind.Utc), "Humidity Sensor", "Offline", "Sensor" },
                    { 10, new DateTime(2025, 8, 10, 12, 10, 0, 0, DateTimeKind.Utc), "Light Meter", "Active", "Meter" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Devices");
        }
    }
}
