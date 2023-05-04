using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialManagmentBedSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BedSetups",
                columns: new[] { "Id", "BedTypeId", "Description", "MaterialId", "Name" },
                values: new object[,]
                {
                    { new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "PEI_F", "", "HTN_CF", "HTN_CF" },
                    { new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "PEI_P", "", "PACF", "PACF" },
                    { new Guid("49fe240b-1dcc-4849-bfbb-7042f766ae5b"), "PEI_P", "", "HTN", "HTN" },
                    { new Guid("6bb28e24-e41b-46ba-bde8-6b68e6ab105f"), "PEI_P", "", "PCTG", "PCTG" },
                    { new Guid("863e7d9e-f156-41b5-a79c-04b7b97b4aed"), "PEI_F", "", "PLA", "PLA" }
                });

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "HTN_CF-AnnealingTemp", new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "AnnealingTemp", 20.0 },
                    { "HTN_CF-PreHeatTemp", new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "PreHeatTemp", 80.0 },
                    { "HTN-AnnealingTemp", new Guid("49fe240b-1dcc-4849-bfbb-7042f766ae5b"), "AnnealingTemp", 20.0 },
                    { "HTN-PreHeatTemp", new Guid("49fe240b-1dcc-4849-bfbb-7042f766ae5b"), "PreHeatTemp", 80.0 },
                    { "PACF-AnnealingTemp", new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "AnnealingTemp", 20.0 },
                    { "PACF-PreHeatTemp", new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "PreHeatTemp", 80.0 },
                    { "PCTG-AnnealingTemp", new Guid("6bb28e24-e41b-46ba-bde8-6b68e6ab105f"), "AnnealingTemp", 20.0 },
                    { "PCTG-PreHeatTemp", new Guid("6bb28e24-e41b-46ba-bde8-6b68e6ab105f"), "PreHeatTemp", 80.0 },
                    { "PLA-AnnealingTemp", new Guid("863e7d9e-f156-41b5-a79c-04b7b97b4aed"), "AnnealingTemp", 20.0 },
                    { "PLA-PreHeatTemp", new Guid("863e7d9e-f156-41b5-a79c-04b7b97b4aed"), "PreHeatTemp", 80.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("49fe240b-1dcc-4849-bfbb-7042f766ae5b"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("6bb28e24-e41b-46ba-bde8-6b68e6ab105f"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("863e7d9e-f156-41b5-a79c-04b7b97b4aed"));
        }
    }
}
