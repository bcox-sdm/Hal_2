using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddPreHeatRanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PreHeatRanges",
                columns: new[] { "Id", "MaxTemperature", "MinTemperature", "OpenDoorMultiplier", "PreHeatTime" },
                values: new object[,]
                {
                    { new Guid("1fa5a2b8-e0df-4a67-b644-fe33979d2b0b"), 120.0, 101.0, 3.0, 60.0 },
                    { new Guid("4a732a00-9306-4efd-ba61-2c4450b0c5fe"), 100.0, 61.0, 2.0, 30.0 },
                    { new Guid("96e069df-e306-4dd7-91cc-440c0d54929e"), 150.0, 121.0, 3.5, 90.0 },
                    { new Guid("ad8708ae-1bd3-49e5-a6d4-bc4fb0e6ae90"), 9999999999999.0, 151.0, 4.0, 120.0 },
                    { new Guid("e11e2113-3c01-4d89-8807-8c327f5be6d9"), 60.0, 0.0, 1.0, 15.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PreHeatRanges",
                keyColumn: "Id",
                keyValue: new Guid("1fa5a2b8-e0df-4a67-b644-fe33979d2b0b"));

            migrationBuilder.DeleteData(
                table: "PreHeatRanges",
                keyColumn: "Id",
                keyValue: new Guid("4a732a00-9306-4efd-ba61-2c4450b0c5fe"));

            migrationBuilder.DeleteData(
                table: "PreHeatRanges",
                keyColumn: "Id",
                keyValue: new Guid("96e069df-e306-4dd7-91cc-440c0d54929e"));

            migrationBuilder.DeleteData(
                table: "PreHeatRanges",
                keyColumn: "Id",
                keyValue: new Guid("ad8708ae-1bd3-49e5-a6d4-bc4fb0e6ae90"));

            migrationBuilder.DeleteData(
                table: "PreHeatRanges",
                keyColumn: "Id",
                keyValue: new Guid("e11e2113-3c01-4d89-8807-8c327f5be6d9"));
        }
    }
}
