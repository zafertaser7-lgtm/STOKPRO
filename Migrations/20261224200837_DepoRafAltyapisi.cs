using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StokSiparisYonetim.Migrations
{
    /// <inheritdoc />
    public partial class DepoRafAltyapisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UrunDepoKonumlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    Bolum = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RafKodu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunDepoKonumlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UrunDepoKonumlari_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UrunDepoKonumlari_UrunId",
                table: "UrunDepoKonumlari",
                column: "UrunId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UrunDepoKonumlari");
        }
    }
}
