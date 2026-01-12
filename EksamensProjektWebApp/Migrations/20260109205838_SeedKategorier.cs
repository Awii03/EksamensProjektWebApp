using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EksamensProjektWebApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedKategorier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Opgaver_UnderKategorier_UnderKategoriId",
                table: "Opgaver");

            migrationBuilder.InsertData(
                table: "Kategorier",
                columns: new[] { "Id", "Navn" },
                values: new object[,]
                {
                    { 1, "Matematik" },
                    { 2, "Dansk" },
                    { 3, "Engelsk" },
                    { 4, "Fysik" }
                });

            migrationBuilder.InsertData(
                table: "UnderKategorier",
                columns: new[] { "Id", "KategoriId", "Navn" },
                values: new object[,]
                {
                    { 1, 1, "Folkeskole" },
                    { 2, 1, "Gymnasie" },
                    { 3, 1, "Universitet" },
                    { 4, 2, "Folkeskole" },
                    { 5, 2, "Gymnasie" },
                    { 6, 3, "Folkeskole" },
                    { 7, 3, "Gymnasie" },
                    { 8, 4, "Gymnasie" },
                    { 9, 4, "Universitet" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Opgaver_UnderKategorier_UnderKategoriId",
                table: "Opgaver",
                column: "UnderKategoriId",
                principalTable: "UnderKategorier",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Opgaver_UnderKategorier_UnderKategoriId",
                table: "Opgaver");

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "UnderKategorier",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Kategorier",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Kategorier",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Kategorier",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Kategorier",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.AddForeignKey(
                name: "FK_Opgaver_UnderKategorier_UnderKategoriId",
                table: "Opgaver",
                column: "UnderKategoriId",
                principalTable: "UnderKategorier",
                principalColumn: "Id");
        }
    }
}
