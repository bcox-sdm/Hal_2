using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class RemovePacF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Update Canisters set MaterialId=NULL where MaterialId='PACF'");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"));

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PACF");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Name", "Description" },
                values: new object[] { "PACF", "PACF" });

            migrationBuilder.InsertData(
                table: "BedSetups",
                columns: new[] { "Id", "BedTypeId", "Description", "MaterialId", "Name" },
                values: new object[] { new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "PEI_P", "", "PACF", "PACF" });

            migrationBuilder.InsertData(
                table: "ChamberSetups",
                columns: new[] { "Id", "MaterialId" },
                values: new object[] { new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "PACF" });

            migrationBuilder.InsertData(
                table: "HeadSetups",
                columns: new[] { "Id", "Description", "MaterialId", "Name", "NozzleId" },
                values: new object[,]
                {
                    { new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), null, "PACF", null, "GEN_V_0.4" },
                    { new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), null, "PACF", null, "GEN_V_0.8" }
                });

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PACF-AnnealingTemp", new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "AnnealingTemp", 20.0 },
                    { "PACF-PreHeatTemp", new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetupParameters",
                columns: new[] { "Id_Combination", "ChamberSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PACF-AnnealingTemp", new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "AnnealingTemp", 20.0 },
                    { "PACF-PreHeatTemp", new Guid("3fb4ce22-1539-4002-87d5-8e1607e16231"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PACF_GEN_V_0.4_BrushTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "BrushTemp", 192.0 },
                    { "PACF_GEN_V_0.4_CalibrationTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "CalibrationTemp", 180.0 },
                    { "PACF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PACF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "ExtruderPeakCurrent", 2.0 },
                    { "PACF_GEN_V_0.4_LoadLength", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "LoadLength", 100.0 },
                    { "PACF_GEN_V_0.4_MaxExtruderCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "MaxExtruderCurrent", 1.5 },
                    { "PACF_GEN_V_0.4_PurgeLength", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "PurgeLength", 30.0 },
                    { "PACF_GEN_V_0.4_PurgeTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "PurgeTemp", 290.0 },
                    { "PACF_GEN_V_0.4_PurgeVelocity", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "PurgeVelocity", 3.0 },
                    { "PACF_GEN_V_0.4_StandbyTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "StandbyTemp", 192.0 },
                    { "PACF_GEN_V_0.4_UnloadCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "UnloadCurrent", 1.5 },
                    { "PACF_GEN_V_0.4_UnloadLength", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "UnloadLength", 100.0 },
                    { "PACF_GEN_V_0.4_UnloadTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "UnloadTemp", 192.0 },
                    { "PACF_GEN_V_0.4_UnloadVelocity", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "UnloadVelocity", 30.0 },
                    { "PACF_GEN_V_0.4_VacuumIdleTime", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_V_0.4_VacuumPrintingTime", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_V_0.4_WipeTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "WipeTemp", 192.0 },
                    { "PACF_GEN_V_0.8_BrushTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "BrushTemp", 192.0 },
                    { "PACF_GEN_V_0.8_CalibrationTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "CalibrationTemp", 180.0 },
                    { "PACF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PACF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "ExtruderPeakCurrent", 2.0 },
                    { "PACF_GEN_V_0.8_LoadLength", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "LoadLength", 100.0 },
                    { "PACF_GEN_V_0.8_MaxExtruderCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "MaxExtruderCurrent", 1.5 },
                    { "PACF_GEN_V_0.8_PurgeLength", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "PurgeLength", 30.0 },
                    { "PACF_GEN_V_0.8_PurgeTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "PurgeTemp", 285.0 },
                    { "PACF_GEN_V_0.8_PurgeVelocity", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "PurgeVelocity", 5.0 },
                    { "PACF_GEN_V_0.8_StandbyTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "StandbyTemp", 192.0 },
                    { "PACF_GEN_V_0.8_UnloadCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "UnloadCurrent", 1.5 },
                    { "PACF_GEN_V_0.8_UnloadLength", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "UnloadLength", 100.0 },
                    { "PACF_GEN_V_0.8_UnloadTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "UnloadTemp", 192.0 },
                    { "PACF_GEN_V_0.8_UnloadVelocity", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "UnloadVelocity", 30.0 },
                    { "PACF_GEN_V_0.8_VacuumIdleTime", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_V_0.8_VacuumPrintingTime", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_V_0.8_WipeTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "WipeTemp", 192.0 }
                });
        }
    }
}
