using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class BecerilerNN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Degerlendirmeler_Isler_IsId",
                table: "Degerlendirmeler");

            migrationBuilder.DropForeignKey(
                name: "FK_Isler_Teklifler_TeklifId",
                table: "Isler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Isler",
                table: "Isler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Degerlendirmeler",
                table: "Degerlendirmeler");

            migrationBuilder.RenameTable(
                name: "Isler",
                newName: "Is");

            migrationBuilder.RenameTable(
                name: "Degerlendirmeler",
                newName: "Degerlendirme");

            migrationBuilder.RenameIndex(
                name: "IX_Isler_TeklifId",
                table: "Is",
                newName: "IX_Is_TeklifId");

            migrationBuilder.RenameIndex(
                name: "IX_Degerlendirmeler_IsId",
                table: "Degerlendirme",
                newName: "IX_Degerlendirme_IsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Is",
                table: "Is",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Degerlendirme",
                table: "Degerlendirme",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Beceriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beceriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FreelancerBecerileri",
                columns: table => new
                {
                    FreelancerId = table.Column<int>(type: "INTEGER", nullable: false),
                    BeceriId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreelancerBecerileri", x => new { x.FreelancerId, x.BeceriId });
                    table.ForeignKey(
                        name: "FK_FreelancerBecerileri_Beceriler_BeceriId",
                        column: x => x.BeceriId,
                        principalTable: "Beceriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FreelancerBecerileri_Freelancerlar_FreelancerId",
                        column: x => x.FreelancerId,
                        principalTable: "Freelancerlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IlanBecerileri",
                columns: table => new
                {
                    IlanId = table.Column<int>(type: "INTEGER", nullable: false),
                    BeceriId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IlanBecerileri", x => new { x.IlanId, x.BeceriId });
                    table.ForeignKey(
                        name: "FK_IlanBecerileri_Beceriler_BeceriId",
                        column: x => x.BeceriId,
                        principalTable: "Beceriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IlanBecerileri_Ilanlar_IlanId",
                        column: x => x.IlanId,
                        principalTable: "Ilanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FreelancerBecerileri_BeceriId",
                table: "FreelancerBecerileri",
                column: "BeceriId");

            migrationBuilder.CreateIndex(
                name: "IX_IlanBecerileri_BeceriId",
                table: "IlanBecerileri",
                column: "BeceriId");

            migrationBuilder.AddForeignKey(
                name: "FK_Degerlendirme_Is_IsId",
                table: "Degerlendirme",
                column: "IsId",
                principalTable: "Is",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Is_Teklifler_TeklifId",
                table: "Is",
                column: "TeklifId",
                principalTable: "Teklifler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Degerlendirme_Is_IsId",
                table: "Degerlendirme");

            migrationBuilder.DropForeignKey(
                name: "FK_Is_Teklifler_TeklifId",
                table: "Is");

            migrationBuilder.DropTable(
                name: "FreelancerBecerileri");

            migrationBuilder.DropTable(
                name: "IlanBecerileri");

            migrationBuilder.DropTable(
                name: "Beceriler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Is",
                table: "Is");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Degerlendirme",
                table: "Degerlendirme");

            migrationBuilder.RenameTable(
                name: "Is",
                newName: "Isler");

            migrationBuilder.RenameTable(
                name: "Degerlendirme",
                newName: "Degerlendirmeler");

            migrationBuilder.RenameIndex(
                name: "IX_Is_TeklifId",
                table: "Isler",
                newName: "IX_Isler_TeklifId");

            migrationBuilder.RenameIndex(
                name: "IX_Degerlendirme_IsId",
                table: "Degerlendirmeler",
                newName: "IX_Degerlendirmeler_IsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Isler",
                table: "Isler",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Degerlendirmeler",
                table: "Degerlendirmeler",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Degerlendirmeler_Isler_IsId",
                table: "Degerlendirmeler",
                column: "IsId",
                principalTable: "Isler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Isler_Teklifler_TeklifId",
                table: "Isler",
                column: "TeklifId",
                principalTable: "Teklifler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
