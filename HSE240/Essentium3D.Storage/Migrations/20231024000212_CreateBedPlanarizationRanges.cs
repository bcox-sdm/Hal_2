using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class CreateBedPlanarizationRanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BedPlanarizationRanges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MinValue = table.Column<double>(type: "REAL", nullable: false),
                    MaxValue = table.Column<double>(type: "REAL", nullable: false),
                    R = table.Column<int>(type: "INTEGER", nullable: false),
                    G = table.Column<int>(type: "INTEGER", nullable: false),
                    B = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BedPlanarizationRanges", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BedPlanarizationRanges",
                columns: new[] { "Id", "B", "G", "MaxValue", "MinValue", "R" },
                values: new object[,]
                {
                    { new Guid("0ec16799-d5fd-44bd-aad8-4a070effe73c"), 36, 10, -0.80000000999999998, -1.0, 135 },
                    { new Guid("1d36ceb1-6b85-4f9d-8d22-8097910697c0"), 241, 230, 0.20000000000000001, 9.9999999999999995E-08, 212 },
                    { new Guid("3b4a1096-62d4-49e2-9d7e-97b8036a6c7a"), 54, 48, -0.60000001000000003, -0.80000000000000004, 190 },
                    { new Guid("7896316e-6b5d-4cb3-af5f-56969a585340"), 142, 175, -0.20000001000000001, -0.40000000000000002, 246 },
                    { new Guid("7a26fa7b-3d10-4b16-96fa-dc43b8a2628f"), 129, 71, 1.0, 8.0000000999999994, 17 },
                    { new Guid("923322ed-441c-41fb-8836-d77157d32f62"), 180, 117, 0.80000000000000004, 6.0000001000000003, 44 },
                    { new Guid("c273e89b-6e68-492e-97a0-0eae3b83b3a1"), 230, 221, -1E-08, -0.20000000000000001, 253 },
                    { new Guid("c7069f0a-3f7a-44aa-971f-c2138404359c"), 246, 246, 0.0, 0.0, 247 },
                    { new Guid("c8c94dae-e9ce-4a9b-bada-290a8408532b"), 225, 203, 0.40000000000000002, 2.0000000999999998, 157 },
                    { new Guid("c945bd3b-fde9-439d-ab7b-058fd444cff8"), 202, 161, 0.59999999999999998, 4.0000001000000003, 89 },
                    { new Guid("e53c03ba-9bd3-4721-8373-2aa5d4559e66"), 92, 115, -0.40000001000000002, -0.59999999999999998, 222 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BedPlanarizationRanges");
        }
    }
}
