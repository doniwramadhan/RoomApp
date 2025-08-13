using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomApp.Migrations
{
    /// <inheritdoc />
    public partial class RenameFaciltyToFacility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Facilty",
                table: "Rooms",
                newName: "Facility");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Facility",
                table: "Rooms",
                newName: "Facilty");
        }
    }
}
