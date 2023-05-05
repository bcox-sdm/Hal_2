using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCanisterIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_2",
                column: "Index",
                value: 1L);

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_3",
                column: "Index",
                value: 0L);

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_4",
                column: "Index",
                value: 1L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_2",
                column: "Index",
                value: 2L);

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_3",
                column: "Index",
                value: 3L);

            migrationBuilder.UpdateData(
                table: "Canisters",
                keyColumn: "Id",
                keyValue: "Canister_4",
                column: "Index",
                value: 4L);
        }
    }
}
