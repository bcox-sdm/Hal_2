using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddPrinterModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PrinterModels",
                columns: new[] { "Model", "BedTypeId", "Description" },
                values: new object[] { "240", null, "HSE 240" });

            migrationBuilder.InsertData(
                table: "ToolHeads",
                columns: new[] { "Id", "Index", "Name", "NozzleId", "PrinterModelId" },
                values: new object[,]
                {
                    { "ToolHead0_240", 0, "ToolHead 1 (T0)", null, "240" },
                    { "ToolHead1_240", 1, "ToolHead 2 (T1)", null, "240" }
                });

            migrationBuilder.InsertData(
                table: "Canisters",
                columns: new[] { "Id", "Index", "MaterialId", "NameIdentification", "ToolHeadId" },
                values: new object[,]
                {
                    { "Canister_1", 0L, null, "Canister 1", "ToolHead0_240" },
                    { "Canister_2", 2L, null, "Canister 2", "ToolHead0_240" },
                    { "Canister_3", 3L, null, "Canister 3", "ToolHead1_240" },
                    { "Canister_4", 4L, null, "Canister 4", "ToolHead1_240" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_1");

            migrationBuilder.DeleteData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_2");

            migrationBuilder.DeleteData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_3");

            migrationBuilder.DeleteData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_4");

            migrationBuilder.DeleteData(
                table: "ToolHeads",
                keyColumn: "Id",
                keyValue: "ToolHead0_240");

            migrationBuilder.DeleteData(
                table: "ToolHeads",
                keyColumn: "Id",
                keyValue: "ToolHead1_240");

            migrationBuilder.DeleteData(
                table: "PrinterModels",
                keyColumn: "Model",
                keyValue: "240");
        }
    }
}
