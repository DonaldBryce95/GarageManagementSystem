using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueMechanicTaskBookingIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MechanicTasks_BookingId",
                table: "MechanicTasks");

            migrationBuilder.CreateIndex(
                name: "IX_MechanicTasks_BookingId",
                table: "MechanicTasks",
                column: "BookingId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MechanicTasks_BookingId",
                table: "MechanicTasks");

            migrationBuilder.CreateIndex(
                name: "IX_MechanicTasks_BookingId",
                table: "MechanicTasks",
                column: "BookingId");
        }
    }
}
