using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class AddIsverenDegerlendirmesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IsverenIcinDegerlendirme",
                table: "Teklifler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsverenIcinPuan",
                table: "Teklifler",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsverenIcinDegerlendirme",
                table: "Teklifler");

            migrationBuilder.DropColumn(
                name: "IsverenIcinPuan",
                table: "Teklifler");
        }
    }
}
