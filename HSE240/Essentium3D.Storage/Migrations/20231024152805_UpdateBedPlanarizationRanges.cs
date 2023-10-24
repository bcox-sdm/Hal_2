using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBedPlanarizationRanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c7069f0a-3f7a-44aa-971f-c2138404359c"),
                columns: new[] { "MaxValue", "MinValue" },
                values: new object[] { 8.9999999999999995E-09, -8.9999999999999995E-09 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c7069f0a-3f7a-44aa-971f-c2138404359c"),
                columns: new[] { "MaxValue", "MinValue" },
                values: new object[] { 0.0, 0.0 });
        }
    }
}
