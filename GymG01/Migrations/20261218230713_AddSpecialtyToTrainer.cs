using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymG01.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecialtyToTrainer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           // migrationBuilder.DropColumn(
               // name: "specailty",
               // table: "Trainers");

            //migrationBuilder.AddColumn<string>(
                //name: "Specialty",
                //table: "Trainers",
                //type: "nvarchar(max)",
                //nullable: false,
                //defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "Trainers");

            migrationBuilder.AddColumn<int>(
                name: "specailty",
                table: "Trainers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
