using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConcertBooking.Api.Migrations;

/// <inheritdoc />
public partial class _20261204101809_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Venues",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Property = table.Column<string>(type: "text", nullable: false),
                OpensAt = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                ClosesAt = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Venues", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Concerts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                BandName = table.Column<string>(type: "text", nullable: false),
                StartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                EndTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                VenueId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Concerts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Concerts_Venues_VenueId",
                    column: x => x.VenueId,
                    principalTable: "Venues",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "Seats",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Position = table.Column<int>(type: "integer", nullable: false),
                Price = table.Column<decimal>(type: "numeric", nullable: false),
                VenueId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Seats", x => x.Id);
                table.ForeignKey(
                    name: "FK_Seats_Venues_VenueId",
                    column: x => x.VenueId,
                    principalTable: "Venues",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Bookings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ConcertId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bookings", x => x.Id);
                table.ForeignKey(
                    name: "FK_Bookings_Concerts_ConcertId",
                    column: x => x.ConcertId,
                    principalTable: "Concerts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BookedSeat",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                BookingId = table.Column<Guid>(type: "uuid", nullable: false),
                ConcertId = table.Column<Guid>(type: "uuid", nullable: false),
                SeatId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookedSeat", x => x.Id);
                table.ForeignKey(
                    name: "FK_BookedSeat_Bookings_BookingId",
                    column: x => x.BookingId,
                    principalTable: "Bookings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BookedSeat_Concerts_ConcertId",
                    column: x => x.ConcertId,
                    principalTable: "Concerts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BookedSeat_Seats_SeatId",
                    column: x => x.SeatId,
                    principalTable: "Seats",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BookedSeat_BookingId",
            table: "BookedSeat",
            column: "BookingId");

        migrationBuilder.CreateIndex(
            name: "IX_BookedSeat_ConcertId_SeatId",
            table: "BookedSeat",
            columns: new[] { "ConcertId", "SeatId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BookedSeat_SeatId",
            table: "BookedSeat",
            column: "SeatId");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_ConcertId",
            table: "Bookings",
            column: "ConcertId");

        migrationBuilder.CreateIndex(
            name: "IX_Concerts_VenueId",
            table: "Concerts",
            column: "VenueId");

        migrationBuilder.CreateIndex(
            name: "IX_Seats_VenueId",
            table: "Seats",
            column: "VenueId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BookedSeat");

        migrationBuilder.DropTable(
            name: "Bookings");

        migrationBuilder.DropTable(
            name: "Seats");

        migrationBuilder.DropTable(
            name: "Concerts");

        migrationBuilder.DropTable(
            name: "Venues");
    }
}
