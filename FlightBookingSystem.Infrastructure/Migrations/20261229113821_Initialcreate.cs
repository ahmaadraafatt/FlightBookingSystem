using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightBookingSystem.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261229113821_Initialcreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Flights",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FlightNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AirlineName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Origin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Destination = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DepartureTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ArrivalTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                TotalSeats = table.Column<int>(type: "int", nullable: false),
                AvailableSeats = table.Column<int>(type: "int", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Flights", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Flights");
    }
}
