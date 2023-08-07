using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialTPU_74Dand9085MissingParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BedSetups",
                columns: new[] { "Id", "BedTypeId", "Description", "MaterialId", "Name" },
                values: new object[,]
                {
                    { new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51"), "PEI_P", "", "TPU_74D", "TPU_74D" },
                    { new Guid("e3aa34cf-6e2d-4204-b8ca-cc15d1aaebbb"), "PEI_F", "", "9085", "9085" }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetups",
                columns: new[] { "Id", "MaterialId" },
                values: new object[,]
                {
                    { new Guid("6708255d-91fd-4d59-bca2-6fd211cf65cd"), "TPU_74D" },
                    { new Guid("a5c703d5-771b-48a7-bc31-e462e0d18b34"), "9085" }
                });

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "9085-AnnealingTemp", new Guid("e3aa34cf-6e2d-4204-b8ca-cc15d1aaebbb"), "AnnealingTemp", 20.0 },
                    { "9085-PreHeatTemp", new Guid("e3aa34cf-6e2d-4204-b8ca-cc15d1aaebbb"), "PreHeatTemp", 80.0 },
                    { "TPU_74D-AnnealingTemp", new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51"), "AnnealingTemp", 20.0 },
                    { "TPU_74D-PreHeatTemp", new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetupParameters",
                columns: new[] { "Id_Combination", "ChamberSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "9085-AnnealingTemp", new Guid("a5c703d5-771b-48a7-bc31-e462e0d18b34"), "AnnealingTemp", 20.0 },
                    { "9085-PreHeatTemp", new Guid("a5c703d5-771b-48a7-bc31-e462e0d18b34"), "PreHeatTemp", 80.0 },
                    { "TPU_74D-AnnealingTemp", new Guid("6708255d-91fd-4d59-bca2-6fd211cf65cd"), "AnnealingTemp", 20.0 },
                    { "TPU_74D-PreHeatTemp", new Guid("6708255d-91fd-4d59-bca2-6fd211cf65cd"), "PreHeatTemp", 80.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("e3aa34cf-6e2d-4204-b8ca-cc15d1aaebbb"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("6708255d-91fd-4d59-bca2-6fd211cf65cd"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("a5c703d5-771b-48a7-bc31-e462e0d18b34"));
        }
    }
}
