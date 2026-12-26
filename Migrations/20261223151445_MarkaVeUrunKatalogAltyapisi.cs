using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StokSiparisYonetim.Migrations
{
    /// <inheritdoc />
    public partial class MarkaVeUrunKatalogAltyapisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CikisYili",
                table: "Urunler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MarkaId",
                table: "Urunler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Markalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarkaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Markalar", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Markalar",
                columns: new[] { "Id", "MarkaAdi" },
                values: new object[,]
                {
                    { 1, "Acer" },
                    { 2, "Apple" },
                    { 3, "ASUS" },
                    { 4, "Canon" },
                    { 5, "Corsair" },
                    { 6, "Dell" },
                    { 7, "HP" },
                    { 8, "Huawei" },
                    { 9, "JBL" },
                    { 10, "Lenovo" },
                    { 11, "Logitech" },
                    { 12, "Microsoft" },
                    { 13, "MSI" },
                    { 14, "Philips" },
                    { 15, "Razer" },
                    { 16, "Samsung" },
                    { 17, "Sony" },
                    { 18, "TP-Link" },
                    { 19, "Xiaomi" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_MarkaId",
                table: "Urunler",
                column: "MarkaId");

            migrationBuilder.CreateIndex(
                name: "IX_Markalar_MarkaAdi",
                table: "Markalar",
                column: "MarkaAdi",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Urunler_Markalar_MarkaId",
                table: "Urunler",
                column: "MarkaId",
                principalTable: "Markalar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Urunler_Markalar_MarkaId",
                table: "Urunler");

            migrationBuilder.DropTable(
                name: "Markalar");

            migrationBuilder.DropIndex(
                name: "IX_Urunler_MarkaId",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "CikisYili",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "MarkaId",
                table: "Urunler");
        }
    }
}
