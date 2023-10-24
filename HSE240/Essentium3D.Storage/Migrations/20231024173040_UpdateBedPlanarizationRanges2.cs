using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBedPlanarizationRanges2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c7069f0a-3f7a-44aa-971f-c2138404359c"));

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c273e89b-6e68-492e-97a0-0eae3b83b3a1"),
                column: "MaxValue",
                value: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c273e89b-6e68-492e-97a0-0eae3b83b3a1"),
                column: "MaxValue",
                value: -1E-08);

            migrationBuilder.InsertData(
                table: "BedPlanarizationRanges",
                columns: new[] { "Id", "B", "G", "MaxValue", "MinValue", "R" },
                values: new object[] { new Guid("c7069f0a-3f7a-44aa-971f-c2138404359c"), 246, 246, 8.9999999999999995E-09, -8.9999999999999995E-09, 247 });
        }
    }
}
