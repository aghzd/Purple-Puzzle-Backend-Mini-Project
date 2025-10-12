using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purple_Puzzle_Backend_Mini_Project.Migrations
{
    /// <inheritdoc />
    public partial class addedClassCategToWork : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClassCategory",
                table: "Works",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClassCategory",
                table: "Works");
        }
    }
}
