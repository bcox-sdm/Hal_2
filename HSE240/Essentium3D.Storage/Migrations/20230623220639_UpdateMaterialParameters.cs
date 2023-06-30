using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMaterialParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_ExtruderContinousCurrent",
                column: "Value",
                value: 1.5);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_LoadLength",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_PurgeLength",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_PurgeTemp",
                column: "Value",
                value: 290.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 255.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 5.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 90.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_LoadLength",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_PurgeLength",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 255.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 5.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 90.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_ExtruderContinousCurrent",
                column: "Value",
                value: 1.5);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_LoadLength",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_PurgeLength",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_PurgeTemp",
                column: "Value",
                value: 290.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_LoadLength",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeLength",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 280.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Name", "Description" },
                values: new object[] { "PET_CF", "PET_CF" });

            migrationBuilder.InsertData(
                table: "BedSetups",
                columns: new[] { "Id", "BedTypeId", "Description", "MaterialId", "Name" },
                values: new object[] { new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"), "PEI_P", "", "PET_CF", "PET_CF" });

            migrationBuilder.InsertData(
                table: "ChamberSetups",
                columns: new[] { "Id", "MaterialId" },
                values: new object[] { new Guid("cb6b675e-07c6-401b-b842-ff0422a00375"), "PET_CF" });

            migrationBuilder.InsertData(
                table: "HeadSetups",
                columns: new[] { "Id", "Description", "MaterialId", "Name", "NozzleId" },
                values: new object[,]
                {
                    { new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), null, "PET_CF", null, "GEN_V_0.8" },
                    { new Guid("41439354-87d3-40f0-b586-dd173b51184a"), null, "PET_CF", null, "GEN_VI_0.4" },
                    { new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), null, "PET_CF", null, "GEN_VI_0.8" },
                    { new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), null, "PET_CF", null, "GEN_V_0.4" }
                });

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PET_CF-PreHeatTemp", new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"), "PreHeatTemp", 80.0 },
                    { "PET_CFF-AnnealingTemp", new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"), "AnnealingTemp", 20.0 }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetupParameters",
                columns: new[] { "Id_Combination", "ChamberSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PET_CF-AnnealingTemp", new Guid("cb6b675e-07c6-401b-b842-ff0422a00375"), "AnnealingTemp", 20.0 },
                    { "PET_CF-PreHeatTemp", new Guid("cb6b675e-07c6-401b-b842-ff0422a00375"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PET_CF_GEN_V_0.4_BrushTemp", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "BrushTemp", 233.0 },
                    { "PET_CF_GEN_V_0.4_CalibrationTemp", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "CalibrationTemp", 233.0 },
                    { "PET_CF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "ExtruderContinousCurrent", 1.5 },
                    { "PET_CF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "ExtruderPeakCurrent", 2.0 },
                    { "PET_CF_GEN_V_0.4_LoadLength", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "LoadLength", 150.0 },
                    { "PET_CF_GEN_V_0.4_MaxExtruderCurrent", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "MaxExtruderCurrent", 1.5 },
                    { "PET_CF_GEN_V_0.4_PurgeLength", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "PurgeLength", 50.0 },
                    { "PET_CF_GEN_V_0.4_PurgeTemp", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "PurgeTemp", 300.0 },
                    { "PET_CF_GEN_V_0.4_PurgeVelocity", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "PurgeVelocity", 3.0 },
                    { "PET_CF_GEN_V_0.4_StandbyTemp", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "StandbyTemp", 180.0 },
                    { "PET_CF_GEN_V_0.4_UnloadCurrent", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "UnloadCurrent", 1.0 },
                    { "PET_CF_GEN_V_0.4_UnloadLength", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "UnloadLength", 100.0 },
                    { "PET_CF_GEN_V_0.4_UnloadTemp", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "UnloadTemp", 255.0 },
                    { "PET_CF_GEN_V_0.4_UnloadVelocity", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "UnloadVelocity", 5.0 },
                    { "PET_CF_GEN_V_0.4_VacuumIdleTime", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "VacuumIdleTime", 50.0 },
                    { "PET_CF_GEN_V_0.4_VacuumPrintingTime", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "VacuumPrintingTime", 90.0 },
                    { "PET_CF_GEN_V_0.4_WipeTemp", new Guid("de687a47-a03d-4954-9e56-7d8160b12910"), "WipeTemp", 250.0 },
                    { "PET_CF_GEN_V_0.8_BrushTemp", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "BrushTemp", 233.0 },
                    { "PET_CF_GEN_V_0.8_CalibrationTemp", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "CalibrationTemp", 233.0 },
                    { "PET_CF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "ExtruderContinousCurrent", 1.0 },
                    { "PET_CF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "ExtruderPeakCurrent", 2.0 },
                    { "PET_CF_GEN_V_0.8_LoadLength", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "LoadLength", 150.0 },
                    { "PET_CF_GEN_V_0.8_MaxExtruderCurrent", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "MaxExtruderCurrent", 1.5 },
                    { "PET_CF_GEN_V_0.8_PurgeLength", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "PurgeLength", 50.0 },
                    { "PET_CF_GEN_V_0.8_PurgeTemp", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "PurgeTemp", 290.0 },
                    { "PET_CF_GEN_V_0.8_PurgeVelocity", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "PurgeVelocity", 5.0 },
                    { "PET_CF_GEN_V_0.8_StandbyTemp", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "StandbyTemp", 180.0 },
                    { "PET_CF_GEN_V_0.8_UnloadCurrent", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "UnloadCurrent", 1.0 },
                    { "PET_CF_GEN_V_0.8_UnloadLength", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "UnloadLength", 100.0 },
                    { "PET_CF_GEN_V_0.8_UnloadTemp", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "UnloadTemp", 255.0 },
                    { "PET_CF_GEN_V_0.8_UnloadVelocity", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "UnloadVelocity", 5.0 },
                    { "PET_CF_GEN_V_0.8_VacuumIdleTime", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "VacuumIdleTime", 50.0 },
                    { "PET_CF_GEN_V_0.8_VacuumPrintingTime", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "VacuumPrintingTime", 90.0 },
                    { "PET_CF_GEN_V_0.8_WipeTemp", new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"), "WipeTemp", 250.0 },
                    { "PET_CF_GEN_VI_0.4_BrushTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "BrushTemp", 233.0 },
                    { "PET_CF_GEN_VI_0.4_CalibrationTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "CalibrationTemp", 233.0 },
                    { "PET_CF_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "ExtruderContinousCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "ExtruderPeakCurrent", 2.0 },
                    { "PET_CF_GEN_VI_0.4_LoadLength", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "LoadLength", 150.0 },
                    { "PET_CF_GEN_VI_0.4_MaxExtruderCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "MaxExtruderCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.4_PurgeLength", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "PurgeLength", 50.0 },
                    { "PET_CF_GEN_VI_0.4_PurgeTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "PurgeTemp", 300.0 },
                    { "PET_CF_GEN_VI_0.4_PurgeVelocity", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "PurgeVelocity", 3.0 },
                    { "PET_CF_GEN_VI_0.4_StandbyTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "StandbyTemp", 180.0 },
                    { "PET_CF_GEN_VI_0.4_UnloadCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadCurrent", 1.0 },
                    { "PET_CF_GEN_VI_0.4_UnloadLength", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadLength", 100.0 },
                    { "PET_CF_GEN_VI_0.4_UnloadTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadTemp", 255.0 },
                    { "PET_CF_GEN_VI_0.4_UnloadVelocity", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadVelocity", 5.0 },
                    { "PET_CF_GEN_VI_0.4_VacuumIdleTime", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "VacuumIdleTime", 50.0 },
                    { "PET_CF_GEN_VI_0.4_VacuumPrintingTime", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "VacuumPrintingTime", 90.0 },
                    { "PET_CF_GEN_VI_0.4_WipeTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "WipeTemp", 250.0 },
                    { "PET_CF_GEN_VI_0.8_BrushTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "BrushTemp", 233.0 },
                    { "PET_CF_GEN_VI_0.8_CalibrationTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "CalibrationTemp", 233.0 },
                    { "PET_CF_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "ExtruderContinousCurrent", 1.0 },
                    { "PET_CF_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "ExtruderPeakCurrent", 2.0 },
                    { "PET_CF_GEN_VI_0.8_LoadLength", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "LoadLength", 150.0 },
                    { "PET_CF_GEN_VI_0.8_MaxExtruderCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "MaxExtruderCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.8_PurgeLength", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "PurgeLength", 50.0 },
                    { "PET_CF_GEN_VI_0.8_PurgeTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "PurgeTemp", 290.0 },
                    { "PET_CF_GEN_VI_0.8_PurgeVelocity", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "PurgeVelocity", 5.0 },
                    { "PET_CF_GEN_VI_0.8_StandbyTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "StandbyTemp", 180.0 },
                    { "PET_CF_GEN_VI_0.8_UnloadCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadCurrent", 1.0 },
                    { "PET_CF_GEN_VI_0.8_UnloadLength", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadLength", 100.0 },
                    { "PET_CF_GEN_VI_0.8_UnloadTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadTemp", 255.0 },
                    { "PET_CF_GEN_VI_0.8_UnloadVelocity", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadVelocity", 5.0 },
                    { "PET_CF_GEN_VI_0.8_VacuumIdleTime", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "VacuumIdleTime", 50.0 },
                    { "PET_CF_GEN_VI_0.8_VacuumPrintingTime", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "VacuumPrintingTime", 90.0 },
                    { "PET_CF_GEN_VI_0.8_WipeTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "WipeTemp", 250.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CFF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("cb6b675e-07c6-401b-b842-ff0422a00375"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("2e221f28-f382-4c6b-9b19-503dec00bd35"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("41439354-87d3-40f0-b586-dd173b51184a"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("de687a47-a03d-4954-9e56-7d8160b12910"));

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PET_CF");

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_ExtruderContinousCurrent",
                column: "Value",
                value: 0.69999999999999996);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_LoadLength",
                column: "Value",
                value: 100.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_PurgeLength",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_PurgeTemp",
                column: "Value",
                value: 285.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadCurrent",
                column: "Value",
                value: 0.40000000000000002);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 0.69999999999999996);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_LoadLength",
                column: "Value",
                value: 100.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_PurgeLength",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadCurrent",
                column: "Value",
                value: 0.40000000000000002);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_ExtruderContinousCurrent",
                column: "Value",
                value: 0.69999999999999996);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_LoadLength",
                column: "Value",
                value: 100.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_PurgeLength",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_PurgeTemp",
                column: "Value",
                value: 280.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadCurrent",
                column: "Value",
                value: 0.40000000000000002);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 0.69999999999999996);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_LoadLength",
                column: "Value",
                value: 100.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeLength",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 275.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadCurrent",
                column: "Value",
                value: 0.40000000000000002);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 202.0);
        }
    }
}
