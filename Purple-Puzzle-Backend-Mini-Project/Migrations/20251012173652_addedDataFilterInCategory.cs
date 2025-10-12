using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purple_Puzzle_Backend_Mini_Project.Migrations
{
    /// <inheritdoc />
    public partial class addedDataFilterInCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DataFilter",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataFilter",
                table: "Categories");
        }
    }
}
