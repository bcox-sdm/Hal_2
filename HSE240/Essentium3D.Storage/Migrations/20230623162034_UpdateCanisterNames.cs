using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCanisterNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_1",
                column: "NameIdentification",
                value: "Canister T0 A");

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_2",
                column: "NameIdentification",
                value: "Canister T0 B");

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_3",
                column: "NameIdentification",
                value: "Canister T1 A");

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_4",
                column: "NameIdentification",
                value: "Canister T1 B");

            migrationBuilder.UpdateData(
                table: "ToolHeads",
                keyColumn: "Id",
                keyValue: "ToolHead0_240",
                column: "Name",
                value: "ToolHead T0");

            migrationBuilder.UpdateData(
                table: "ToolHeads",
                keyColumn: "Id",
                keyValue: "ToolHead1_240",
                column: "Name",
                value: "ToolHead T1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_1",
                column: "NameIdentification",
                value: "Canister 0");

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_2",
                column: "NameIdentification",
                value: "Canister 1");

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_3",
                column: "NameIdentification",
                value: "Canister 2");

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_4",
                column: "NameIdentification",
                value: "Canister 3");

            migrationBuilder.UpdateData(
                table: "ToolHeads",
                keyColumn: "Id",
                keyValue: "ToolHead0_240",
                column: "Name",
                value: "ToolHead 1 (T0)");

            migrationBuilder.UpdateData(
                table: "ToolHeads",
                keyColumn: "Id",
                keyValue: "ToolHead1_240",
                column: "Name",
                value: "ToolHead 2 (T1)");
        }
    }
}
