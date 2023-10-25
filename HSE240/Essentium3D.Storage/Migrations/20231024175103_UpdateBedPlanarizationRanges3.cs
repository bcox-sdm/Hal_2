using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBedPlanarizationRanges3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("7a26fa7b-3d10-4b16-96fa-dc43b8a2628f"),
                column: "MinValue",
                value: 0.80000000999999998);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("923322ed-441c-41fb-8836-d77157d32f62"),
                column: "MinValue",
                value: 0.60000001000000003);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c273e89b-6e68-492e-97a0-0eae3b83b3a1"),
                column: "MaxValue",
                value: -9.9999999999999995E-08);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c8c94dae-e9ce-4a9b-bada-290a8408532b"),
                column: "MinValue",
                value: 0.20000001000000001);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c945bd3b-fde9-439d-ab7b-058fd444cff8"),
                column: "MinValue",
                value: 0.40000001000000002);

            migrationBuilder.InsertData(
                table: "BedPlanarizationRanges",
                columns: new[] { "Id", "B", "G", "MaxValue", "MinValue", "R" },
                values: new object[] { new Guid("2d36ceb1-6b85-4f9d-8d22-8097910697c0"), 246, 246, 0.0, 0.0, 247 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("2d36ceb1-6b85-4f9d-8d22-8097910697c0"));

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("7a26fa7b-3d10-4b16-96fa-dc43b8a2628f"),
                column: "MinValue",
                value: 8.0000000999999994);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("923322ed-441c-41fb-8836-d77157d32f62"),
                column: "MinValue",
                value: 6.0000001000000003);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c273e89b-6e68-492e-97a0-0eae3b83b3a1"),
                column: "MaxValue",
                value: 0.0);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c8c94dae-e9ce-4a9b-bada-290a8408532b"),
                column: "MinValue",
                value: 2.0000000999999998);

            migrationBuilder.UpdateData(
                table: "BedPlanarizationRanges",
                keyColumn: "Id",
                keyValue: new Guid("c945bd3b-fde9-439d-ab7b-058fd444cff8"),
                column: "MinValue",
                value: 4.0000001000000003);
        }
    }
}
