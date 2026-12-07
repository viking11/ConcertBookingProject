using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConcertBooking.Api.Migrations;

/// <inheritdoc />
public partial class _20261207120015_VenueModelFix : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BookedSeat_Bookings_BookingId",
            table: "BookedSeat");

        migrationBuilder.DropForeignKey(
            name: "FK_BookedSeat_Concerts_ConcertId",
            table: "BookedSeat");

        migrationBuilder.DropForeignKey(
            name: "FK_BookedSeat_Seats_SeatId",
            table: "BookedSeat");

        migrationBuilder.DropPrimaryKey(
            name: "PK_BookedSeat",
            table: "BookedSeat");

        migrationBuilder.RenameTable(
            name: "BookedSeat",
            newName: "BookedSeats");

        migrationBuilder.RenameIndex(
            name: "IX_BookedSeat_SeatId",
            table: "BookedSeats",
            newName: "IX_BookedSeats_SeatId");

        migrationBuilder.RenameIndex(
            name: "IX_BookedSeat_ConcertId_SeatId",
            table: "BookedSeats",
            newName: "IX_BookedSeats_ConcertId_SeatId");

        migrationBuilder.RenameIndex(
            name: "IX_BookedSeat_BookingId",
            table: "BookedSeats",
            newName: "IX_BookedSeats_BookingId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_BookedSeats",
            table: "BookedSeats",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_BookedSeats_Bookings_BookingId",
            table: "BookedSeats",
            column: "BookingId",
            principalTable: "Bookings",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_BookedSeats_Concerts_ConcertId",
            table: "BookedSeats",
            column: "ConcertId",
            principalTable: "Concerts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_BookedSeats_Seats_SeatId",
            table: "BookedSeats",
            column: "SeatId",
            principalTable: "Seats",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BookedSeats_Bookings_BookingId",
            table: "BookedSeats");

        migrationBuilder.DropForeignKey(
            name: "FK_BookedSeats_Concerts_ConcertId",
            table: "BookedSeats");

        migrationBuilder.DropForeignKey(
            name: "FK_BookedSeats_Seats_SeatId",
            table: "BookedSeats");

        migrationBuilder.DropPrimaryKey(
            name: "PK_BookedSeats",
            table: "BookedSeats");

        migrationBuilder.RenameTable(
            name: "BookedSeats",
            newName: "BookedSeat");

        migrationBuilder.RenameIndex(
            name: "IX_BookedSeats_SeatId",
            table: "BookedSeat",
            newName: "IX_BookedSeat_SeatId");

        migrationBuilder.RenameIndex(
            name: "IX_BookedSeats_ConcertId_SeatId",
            table: "BookedSeat",
            newName: "IX_BookedSeat_ConcertId_SeatId");

        migrationBuilder.RenameIndex(
            name: "IX_BookedSeats_BookingId",
            table: "BookedSeat",
            newName: "IX_BookedSeat_BookingId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_BookedSeat",
            table: "BookedSeat",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_BookedSeat_Bookings_BookingId",
            table: "BookedSeat",
            column: "BookingId",
            principalTable: "Bookings",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_BookedSeat_Concerts_ConcertId",
            table: "BookedSeat",
            column: "ConcertId",
            principalTable: "Concerts",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_BookedSeat_Seats_SeatId",
            table: "BookedSeat",
            column: "SeatId",
            principalTable: "Seats",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
