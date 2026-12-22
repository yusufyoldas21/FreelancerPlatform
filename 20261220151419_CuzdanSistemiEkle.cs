using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class CuzdanSistemiEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "OdemeTarihi",
                table: "Teklifler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OdemeYapildi",
                table: "Teklifler",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Bakiye",
                table: "Isverenler",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Bakiye",
                table: "Freelancerlar",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "CuzdanIslemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KullaniciRol = table.Column<string>(type: "TEXT", nullable: false),
                    KullaniciId = table.Column<int>(type: "INTEGER", nullable: false),
                    IslemTuru = table.Column<string>(type: "TEXT", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: false),
                    Durum = table.Column<string>(type: "TEXT", nullable: false),
                    Iban = table.Column<string>(type: "TEXT", nullable: true),
                    TeklifId = table.Column<int>(type: "INTEGER", nullable: true),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuzdanIslemleri", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CuzdanIslemleri");

            migrationBuilder.DropColumn(
                name: "OdemeTarihi",
                table: "Teklifler");

            migrationBuilder.DropColumn(
                name: "OdemeYapildi",
                table: "Teklifler");

            migrationBuilder.DropColumn(
                name: "Bakiye",
                table: "Isverenler");

            migrationBuilder.DropColumn(
                name: "Bakiye",
                table: "Freelancerlar");
        }
    }
}
