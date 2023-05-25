using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceMode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MaintenanceModeTables",
                columns: new[] { "Id", "MaintenanceModeId", "PosX", "PosY", "PosZ" },
                values: new object[,]
                {
                    { new Guid("08910255-f61b-418a-8666-bbcd30cd57be"), 3, 0.0, 0.0, 300.0 },
                    { new Guid("1e78f136-d181-4b64-87fe-97b395b75988"), 4, 222.0, 380.0, 20.0 },
                    { new Guid("23528b02-a12c-49bc-87b0-576362b40d52"), 0, 222.0, 380.0, 370.0 },
                    { new Guid("30af85f8-cacd-4592-ae71-7b3501ab232b"), 1, 0.0, 0.0, 300.0 },
                    { new Guid("30f4d64b-abf4-441c-932b-5f76d1f23bc1"), 2, 0.0, 0.0, 300.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MaintenanceModeTables",
                keyColumn: "Id",
                keyValue: new Guid("08910255-f61b-418a-8666-bbcd30cd57be"));

            migrationBuilder.DeleteData(
                table: "MaintenanceModeTables",
                keyColumn: "Id",
                keyValue: new Guid("1e78f136-d181-4b64-87fe-97b395b75988"));

            migrationBuilder.DeleteData(
                table: "MaintenanceModeTables",
                keyColumn: "Id",
                keyValue: new Guid("23528b02-a12c-49bc-87b0-576362b40d52"));

            migrationBuilder.DeleteData(
                table: "MaintenanceModeTables",
                keyColumn: "Id",
                keyValue: new Guid("30af85f8-cacd-4592-ae71-7b3501ab232b"));

            migrationBuilder.DeleteData(
                table: "MaintenanceModeTables",
                keyColumn: "Id",
                keyValue: new Guid("30f4d64b-abf4-441c-932b-5f76d1f23bc1"));
        }
    }
}
