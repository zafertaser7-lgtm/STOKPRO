using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StokSiparisYonetim.Migrations
{
    /// <inheritdoc />
    public partial class UrunModeliYonetimi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Urunler_Markalar_MarkaId",
                table: "Urunler");

            migrationBuilder.RenameColumn(
                name: "CikisYili",
                table: "Urunler",
                newName: "UrunModeliId");

            migrationBuilder.CreateTable(
                name: "UrunModelleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MarkaId = table.Column<int>(type: "int", nullable: false),
                    KategoriId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunModelleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UrunModelleri_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UrunModelleri_Markalar_MarkaId",
                        column: x => x.MarkaId,
                        principalTable: "Markalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_UrunModeliId",
                table: "Urunler",
                column: "UrunModeliId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunModelleri_KategoriId",
                table: "UrunModelleri",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunModelleri_MarkaId_KategoriId_ModelAdi",
                table: "UrunModelleri",
                columns: new[] { "MarkaId", "KategoriId", "ModelAdi" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Urunler_Markalar_MarkaId",
                table: "Urunler",
                column: "MarkaId",
                principalTable: "Markalar",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Urunler_UrunModelleri_UrunModeliId",
                table: "Urunler",
                column: "UrunModeliId",
                principalTable: "UrunModelleri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Urunler_Markalar_MarkaId",
                table: "Urunler");

            migrationBuilder.DropForeignKey(
                name: "FK_Urunler_UrunModelleri_UrunModeliId",
                table: "Urunler");

            migrationBuilder.DropTable(
                name: "UrunModelleri");

            migrationBuilder.DropIndex(
                name: "IX_Urunler_UrunModeliId",
                table: "Urunler");

            migrationBuilder.RenameColumn(
                name: "UrunModeliId",
                table: "Urunler",
                newName: "CikisYili");

            migrationBuilder.AddForeignKey(
                name: "FK_Urunler_Markalar_MarkaId",
                table: "Urunler",
                column: "MarkaId",
                principalTable: "Markalar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
