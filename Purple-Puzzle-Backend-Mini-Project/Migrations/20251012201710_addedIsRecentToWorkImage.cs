using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purple_Puzzle_Backend_Mini_Project.Migrations
{
    /// <inheritdoc />
    public partial class addedIsRecentToWorkImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRecent",
                table: "WorkImages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRecent",
                table: "WorkImages");
        }
    }
}
