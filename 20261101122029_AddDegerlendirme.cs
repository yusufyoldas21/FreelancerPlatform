using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class AddDegerlendirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Degerlendirme",
                table: "Teklifler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Puan",
                table: "Teklifler",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Degerlendirme",
                table: "Teklifler");

            migrationBuilder.DropColumn(
                name: "Puan",
                table: "Teklifler");
        }
    }
}
