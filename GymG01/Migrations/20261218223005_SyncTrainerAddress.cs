using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymG01.Migrations
{
    /// <inheritdoc />
    public partial class SyncTrainerAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_Country",
                table: "Trainers",
                newName: "Address_City");

            migrationBuilder.RenameColumn(
                name: "Address_Country",
                table: "Members",
                newName: "Address_City");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_City",
                table: "Trainers",
                newName: "Address_Country");

            migrationBuilder.RenameColumn(
                name: "Address_City",
                table: "Members",
                newName: "Address_Country");
        }
    }
}
