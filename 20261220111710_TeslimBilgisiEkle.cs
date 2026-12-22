using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class TeslimBilgisiEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TeslimNotu",
                table: "Teklifler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TeslimTarihi",
                table: "Teklifler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TeslimNotu",
                table: "Teklifler");

            migrationBuilder.DropColumn(
                name: "TeslimTarihi",
                table: "Teklifler");
        }
    }
}
