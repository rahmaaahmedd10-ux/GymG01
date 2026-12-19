using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymG01.Migrations
{
    /// <inheritdoc />
    public partial class AddMemberImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Members",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
                //name: "ImageUrl",
               // table: "Members");
        }
    }
}
