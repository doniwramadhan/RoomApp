using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomApp.Migrations
{
    /// <inheritdoc />
    public partial class RenameAvailabiltyToAvailability : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Availabilty",
                table: "Rooms",
                newName: "Availability");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Availability",
                table: "Rooms",
                newName: "Availabilty");
        }
    }
}
