using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialManagmentSTP1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BedTypes",
                columns: new[] { "Type", "Description" },
                values: new object[,]
                {
                    { "PEI_F", "PEI Film" },
                    { "PEI_P", "PEI Powdercoat" }
                });

            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Name", "Description" },
                values: new object[,]
                {
                    { "HTN", "HTN" },
                    { "HTN_CF", "HTN_CF" },
                    { "PACF", "PACF" },
                    { "PCTG", "PCTG" },
                    { "PLA", "PLA" }
                });

            migrationBuilder.InsertData(
                table: "Nozzles",
                columns: new[] { "Name", "Description" },
                values: new object[,]
                {
                    { "GEN_V_0.4", "GEN_V_0.4" },
                    { "GEN_V_0.8", "GEN_V_0.8" },
                    { "GEN_VI_0.4", "GEN_VI_0.4" },
                    { "GEN_VI_0.8", "GEN_VI_0.8" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedTypes",
                keyColumn: "Type",
                keyValue: "PEI_F");

            migrationBuilder.DeleteData(
                table: "BedTypes",
                keyColumn: "Type",
                keyValue: "PEI_P");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "HTN");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "HTN_CF");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PACF");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PCTG");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PLA");

            migrationBuilder.DeleteData(
                table: "Nozzles",
                keyColumn: "Name",
                keyValue: "GEN_V_0.4");

            migrationBuilder.DeleteData(
                table: "Nozzles",
                keyColumn: "Name",
                keyValue: "GEN_V_0.8");

            migrationBuilder.DeleteData(
                table: "Nozzles",
                keyColumn: "Name",
                keyValue: "GEN_VI_0.4");

            migrationBuilder.DeleteData(
                table: "Nozzles",
                keyColumn: "Name",
                keyValue: "GEN_VI_0.8");
        }
    }
}
