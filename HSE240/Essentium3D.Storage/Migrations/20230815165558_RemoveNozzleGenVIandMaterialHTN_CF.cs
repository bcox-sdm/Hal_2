using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class RemoveNozzleGenVIandMaterialHTN_CF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql("Update ToolHeads set NozzleID=NULL where NozzleID='GEN_VI_0.4'");
            migrationBuilder.Sql("Update ToolHeads set NozzleID=NULL where NozzleID='GEN_VI_0.8'");

            migrationBuilder.Sql("Update Canisters set MaterialId=NULL where MaterialId='HTN_CF'");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_WipeTemp");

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
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"));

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
                keyValue: new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("5f57c061-37ec-4415-b98f-269b568e024e"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("7983e86b-202a-4673-8dbe-287185544e0f"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"));

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "HTN_CF");

            migrationBuilder.DeleteData(
                table: "Nozzles",
                keyColumn: "Name",
                keyValue: "GEN_VI_0.4");

            migrationBuilder.DeleteData(
                table: "Nozzles",
                keyColumn: "Name",
                keyValue: "GEN_VI_0.8");

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 160.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.5);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 160.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.5);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_ExtruderContinousCurrent",
                column: "Value",
                value: 1.5);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_LoadLength",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_PurgeLength",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 160.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.5);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_LoadLength",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_PurgeLength",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 275.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 160.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 260.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 202.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_ExtruderContinousCurrent",
                column: "Value",
                value: 0.69999999999999996);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_LoadLength",
                column: "Value",
                value: 100.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_PurgeLength",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_StandbyTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 0.69999999999999996);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_LoadLength",
                column: "Value",
                value: 100.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_PurgeLength",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 270.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_StandbyTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 30.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 178.0);

            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Name", "Description" },
                values: new object[] { "HTN_CF", "HTN_CF" });

            migrationBuilder.InsertData(
                table: "Nozzles",
                columns: new[] { "Name", "Description" },
                values: new object[,]
                {
                    { "GEN_VI_0.4", "GEN_VI_0.4" },
                    { "GEN_VI_0.8", "GEN_VI_0.8" }
                });

            migrationBuilder.InsertData(
                table: "BedSetups",
                columns: new[] { "Id", "BedTypeId", "Description", "MaterialId", "Name" },
                values: new object[] { new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "PEI_F", "", "HTN_CF", "HTN_CF" });

            migrationBuilder.InsertData(
                table: "ChamberSetups",
                columns: new[] { "Id", "MaterialId" },
                values: new object[] { new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "HTN_CF" });

            migrationBuilder.InsertData(
                table: "HeadSetups",
                columns: new[] { "Id", "Description", "MaterialId", "Name", "NozzleId" },
                values: new object[,]
                {
                    { new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), null, "PLA", null, "GEN_VI_0.8" },
                    { new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), null, "PLA", null, "GEN_VI_0.4" },
                    { new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), null, "TPU_74D", null, "GEN_VI_0.4" },
                    { new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), null, "HTN_CF", null, "GEN_VI_0.4" },
                    { new Guid("41439354-87d3-40f0-b586-dd173b51184a"), null, "PET_CF", null, "GEN_VI_0.4" },
                    { new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), null, "PET_CF", null, "GEN_VI_0.8" },
                    { new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), null, "PCTG", null, "GEN_VI_0.4" },
                    { new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), null, "PACF", null, "GEN_VI_0.4" },
                    { new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), null, "TPU_74D", null, "GEN_VI_0.8" },
                    { new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), null, "PACF", null, "GEN_VI_0.8" },
                    { new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), null, "9085", null, "GEN_VI_0.8" },
                    { new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), null, "HTN_CF", null, "GEN_V_0.8" },
                    { new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), null, "HTN", null, "GEN_VI_0.8" },
                    { new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), null, "PCTG", null, "GEN_VI_0.8" },
                    { new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), null, "9085", null, "GEN_VI_0.4" },
                    { new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), null, "HTN", null, "GEN_VI_0.4" },
                    { new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), null, "HTN_CF", null, "GEN_VI_0.8" },
                    { new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), null, "HTN_CF", null, "GEN_V_0.4" }
                });

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "HTN_CF-AnnealingTemp", new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "AnnealingTemp", 20.0 },
                    { "HTN_CF-PreHeatTemp", new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetupParameters",
                columns: new[] { "Id_Combination", "ChamberSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "HTN_CF-AnnealingTemp", new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "AnnealingTemp", 20.0 },
                    { "HTN_CF-PreHeatTemp", new Guid("15568ca8-7d53-4c62-89ab-3bada4836f62"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "9085_GEN_VI_0.4_BrushTemp", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "BrushTemp", 280.0 },
                    { "9085_GEN_VI_0.4_CalibrationTemp", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "CalibrationTemp", 180.0 },
                    { "9085_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "ExtruderContinousCurrent", 1.5 },
                    { "9085_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "ExtruderPeakCurrent", 2.0 },
                    { "9085_GEN_VI_0.4_LoadLength", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "LoadLength", 150.0 },
                    { "9085_GEN_VI_0.4_MaxExtruderCurrent", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "MaxExtruderCurrent", 1.5 },
                    { "9085_GEN_VI_0.4_PurgeLength", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "PurgeLength", 50.0 },
                    { "9085_GEN_VI_0.4_PurgeTemp", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "PurgeTemp", 425.0 },
                    { "9085_GEN_VI_0.4_PurgeVelocity", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "PurgeVelocity", 3.0 },
                    { "9085_GEN_VI_0.4_StandbyTemp", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "StandbyTemp", 180.0 },
                    { "9085_GEN_VI_0.4_UnloadCurrent", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "UnloadCurrent", 1.5 },
                    { "9085_GEN_VI_0.4_UnloadLength", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "UnloadLength", 100.0 },
                    { "9085_GEN_VI_0.4_UnloadTemp", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "UnloadTemp", 360.0 },
                    { "9085_GEN_VI_0.4_UnloadVelocity", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "UnloadVelocity", 5.0 },
                    { "9085_GEN_VI_0.4_VacuumIdleTime", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "VacuumIdleTime", 70.0 },
                    { "9085_GEN_VI_0.4_VacuumPrintingTime", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "VacuumPrintingTime", 95.0 },
                    { "9085_GEN_VI_0.4_WipeTemp", new Guid("c0f34b69-1a59-4440-bc61-16078d25943e"), "WipeTemp", 290.0 },
                    { "9085_GEN_VI_0.8_BrushTemp", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "BrushTemp", 280.0 },
                    { "9085_GEN_VI_0.8_CalibrationTemp", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "CalibrationTemp", 180.0 },
                    { "9085_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "ExtruderContinousCurrent", 1.5 },
                    { "9085_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "ExtruderPeakCurrent", 2.0 },
                    { "9085_GEN_VI_0.8_LoadLength", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "LoadLength", 150.0 },
                    { "9085_GEN_VI_0.8_MaxExtruderCurrent", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "MaxExtruderCurrent", 1.5 },
                    { "9085_GEN_VI_0.8_PurgeLength", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "PurgeLength", 50.0 },
                    { "9085_GEN_VI_0.8_PurgeTemp", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "PurgeTemp", 425.0 },
                    { "9085_GEN_VI_0.8_PurgeVelocity", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "PurgeVelocity", 5.0 },
                    { "9085_GEN_VI_0.8_StandbyTemp", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "StandbyTemp", 180.0 },
                    { "9085_GEN_VI_0.8_UnloadCurrent", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "UnloadCurrent", 1.5 },
                    { "9085_GEN_VI_0.8_UnloadLength", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "UnloadLength", 100.0 },
                    { "9085_GEN_VI_0.8_UnloadTemp", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "UnloadTemp", 360.0 },
                    { "9085_GEN_VI_0.8_UnloadVelocity", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "UnloadVelocity", 5.0 },
                    { "9085_GEN_VI_0.8_VacuumIdleTime", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "VacuumIdleTime", 70.0 },
                    { "9085_GEN_VI_0.8_VacuumPrintingTime", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "VacuumPrintingTime", 95.0 },
                    { "9085_GEN_VI_0.8_WipeTemp", new Guid("8ffaf2e2-b3cd-4820-be63-708675e6bf9a"), "WipeTemp", 290.0 },
                    { "HTN_CF_GEN_V_0.4_BrushTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "BrushTemp", 234.0 },
                    { "HTN_CF_GEN_V_0.4_CalibrationTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "CalibrationTemp", 180.0 },
                    { "HTN_CF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "HTN_CF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_CF_GEN_V_0.4_LoadLength", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "LoadLength", 100.0 },
                    { "HTN_CF_GEN_V_0.4_MaxExtruderCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.4_PurgeLength", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "PurgeLength", 30.0 },
                    { "HTN_CF_GEN_V_0.4_PurgeTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "PurgeTemp", 290.0 },
                    { "HTN_CF_GEN_V_0.4_PurgeVelocity", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "PurgeVelocity", 3.0 },
                    { "HTN_CF_GEN_V_0.4_StandbyTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "StandbyTemp", 234.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "UnloadCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.4_UnloadLength", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "UnloadLength", 100.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "UnloadTemp", 234.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadVelocity", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "UnloadVelocity", 30.0 },
                    { "HTN_CF_GEN_V_0.4_VacuumIdleTime", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_V_0.4_VacuumPrintingTime", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_V_0.4_WipeTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "WipeTemp", 234.0 },
                    { "HTN_CF_GEN_V_0.8_BrushTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "BrushTemp", 234.0 },
                    { "HTN_CF_GEN_V_0.8_CalibrationTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "CalibrationTemp", 180.0 },
                    { "HTN_CF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "HTN_CF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_CF_GEN_V_0.8_LoadLength", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "LoadLength", 100.0 },
                    { "HTN_CF_GEN_V_0.8_MaxExtruderCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.8_PurgeLength", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "PurgeLength", 30.0 },
                    { "HTN_CF_GEN_V_0.8_PurgeTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "PurgeTemp", 285.0 },
                    { "HTN_CF_GEN_V_0.8_PurgeVelocity", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "PurgeVelocity", 5.0 },
                    { "HTN_CF_GEN_V_0.8_StandbyTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "StandbyTemp", 234.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "UnloadCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.8_UnloadLength", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "UnloadLength", 100.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "UnloadTemp", 234.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadVelocity", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "UnloadVelocity", 30.0 },
                    { "HTN_CF_GEN_V_0.8_VacuumIdleTime", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_V_0.8_VacuumPrintingTime", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_V_0.8_WipeTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "WipeTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.4_BrushTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "BrushTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.4_CalibrationTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "CalibrationTemp", 180.0 },
                    { "HTN_CF_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "HTN_CF_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_CF_GEN_VI_0.4_LoadLength", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "LoadLength", 100.0 },
                    { "HTN_CF_GEN_VI_0.4_MaxExtruderCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_CF_GEN_VI_0.4_PurgeLength", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "PurgeLength", 30.0 },
                    { "HTN_CF_GEN_VI_0.4_PurgeTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "PurgeTemp", 285.0 },
                    { "HTN_CF_GEN_VI_0.4_PurgeVelocity", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "PurgeVelocity", 3.0 },
                    { "HTN_CF_GEN_VI_0.4_StandbyTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "StandbyTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.4_UnloadCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "UnloadCurrent", 1.5 },
                    { "HTN_CF_GEN_VI_0.4_UnloadLength", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "UnloadLength", 100.0 },
                    { "HTN_CF_GEN_VI_0.4_UnloadTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "UnloadTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.4_UnloadVelocity", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "UnloadVelocity", 30.0 },
                    { "HTN_CF_GEN_VI_0.4_VacuumIdleTime", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_VI_0.4_VacuumPrintingTime", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_VI_0.4_WipeTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "WipeTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.8_BrushTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "BrushTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.8_CalibrationTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "CalibrationTemp", 180.0 },
                    { "HTN_CF_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "HTN_CF_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_CF_GEN_VI_0.8_LoadLength", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "LoadLength", 100.0 },
                    { "HTN_CF_GEN_VI_0.8_MaxExtruderCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_CF_GEN_VI_0.8_PurgeLength", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "PurgeLength", 30.0 },
                    { "HTN_CF_GEN_VI_0.8_PurgeTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "PurgeTemp", 280.0 },
                    { "HTN_CF_GEN_VI_0.8_PurgeVelocity", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "PurgeVelocity", 5.0 },
                    { "HTN_CF_GEN_VI_0.8_StandbyTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "StandbyTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.8_UnloadCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "UnloadCurrent", 1.5 },
                    { "HTN_CF_GEN_VI_0.8_UnloadLength", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "UnloadLength", 100.0 },
                    { "HTN_CF_GEN_VI_0.8_UnloadTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "UnloadTemp", 234.0 },
                    { "HTN_CF_GEN_VI_0.8_UnloadVelocity", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "UnloadVelocity", 30.0 },
                    { "HTN_CF_GEN_VI_0.8_VacuumIdleTime", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_VI_0.8_VacuumPrintingTime", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_VI_0.8_WipeTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "WipeTemp", 234.0 },
                    { "HTN_GEN_VI_0.4_BrushTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "BrushTemp", 233.0 },
                    { "HTN_GEN_VI_0.4_CalibrationTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "CalibrationTemp", 180.0 },
                    { "HTN_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "HTN_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_GEN_VI_0.4_LoadLength", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "LoadLength", 100.0 },
                    { "HTN_GEN_VI_0.4_MaxExtruderCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_GEN_VI_0.4_PurgeLength", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "PurgeLength", 30.0 },
                    { "HTN_GEN_VI_0.4_PurgeTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "PurgeTemp", 280.0 },
                    { "HTN_GEN_VI_0.4_PurgeVelocity", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "PurgeVelocity", 3.0 },
                    { "HTN_GEN_VI_0.4_StandbyTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "StandbyTemp", 233.0 },
                    { "HTN_GEN_VI_0.4_UnloadCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "UnloadCurrent", 1.5 },
                    { "HTN_GEN_VI_0.4_UnloadLength", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "UnloadLength", 100.0 },
                    { "HTN_GEN_VI_0.4_UnloadTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "UnloadTemp", 233.0 },
                    { "HTN_GEN_VI_0.4_UnloadVelocity", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "UnloadVelocity", 30.0 },
                    { "HTN_GEN_VI_0.4_VacuumIdleTime", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "VacuumIdleTime", 80.0 },
                    { "HTN_GEN_VI_0.4_VacuumPrintingTime", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "VacuumPrintingTime", 96.0 },
                    { "HTN_GEN_VI_0.4_WipeTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "WipeTemp", 233.0 },
                    { "HTN_GEN_VI_0.8_BrushTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "BrushTemp", 233.0 },
                    { "HTN_GEN_VI_0.8_CalibrationTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "CalibrationTemp", 180.0 },
                    { "HTN_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "HTN_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_GEN_VI_0.8_LoadLength", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "LoadLength", 100.0 },
                    { "HTN_GEN_VI_0.8_MaxExtruderCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_GEN_VI_0.8_PurgeLength", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "PurgeLength", 30.0 },
                    { "HTN_GEN_VI_0.8_PurgeTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "PurgeTemp", 280.0 },
                    { "HTN_GEN_VI_0.8_PurgeVelocity", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "PurgeVelocity", 5.0 },
                    { "HTN_GEN_VI_0.8_StandbyTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "StandbyTemp", 233.0 },
                    { "HTN_GEN_VI_0.8_UnloadCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "UnloadCurrent", 1.5 },
                    { "HTN_GEN_VI_0.8_UnloadLength", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "UnloadLength", 100.0 },
                    { "HTN_GEN_VI_0.8_UnloadTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "UnloadTemp", 233.0 },
                    { "HTN_GEN_VI_0.8_UnloadVelocity", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "UnloadVelocity", 30.0 },
                    { "HTN_GEN_VI_0.8_VacuumIdleTime", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "VacuumIdleTime", 80.0 },
                    { "HTN_GEN_VI_0.8_VacuumPrintingTime", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "VacuumPrintingTime", 96.0 },
                    { "HTN_GEN_VI_0.8_WipeTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "WipeTemp", 233.0 },
                    { "PACF_GEN_VI_0.4_BrushTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "BrushTemp", 192.0 },
                    { "PACF_GEN_VI_0.4_CalibrationTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "CalibrationTemp", 180.0 },
                    { "PACF_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PACF_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "ExtruderPeakCurrent", 2.0 },
                    { "PACF_GEN_VI_0.4_LoadLength", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "LoadLength", 100.0 },
                    { "PACF_GEN_VI_0.4_MaxExtruderCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "MaxExtruderCurrent", 1.5 },
                    { "PACF_GEN_VI_0.4_PurgeLength", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "PurgeLength", 30.0 },
                    { "PACF_GEN_VI_0.4_PurgeTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "PurgeTemp", 280.0 },
                    { "PACF_GEN_VI_0.4_PurgeVelocity", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "PurgeVelocity", 3.0 },
                    { "PACF_GEN_VI_0.4_StandbyTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "StandbyTemp", 192.0 },
                    { "PACF_GEN_VI_0.4_UnloadCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "UnloadCurrent", 1.5 },
                    { "PACF_GEN_VI_0.4_UnloadLength", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "UnloadLength", 100.0 },
                    { "PACF_GEN_VI_0.4_UnloadTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "UnloadTemp", 192.0 },
                    { "PACF_GEN_VI_0.4_UnloadVelocity", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "UnloadVelocity", 30.0 },
                    { "PACF_GEN_VI_0.4_VacuumIdleTime", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_VI_0.4_VacuumPrintingTime", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_VI_0.4_WipeTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "WipeTemp", 192.0 },
                    { "PACF_GEN_VI_0.8_BrushTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "BrushTemp", 192.0 },
                    { "PACF_GEN_VI_0.8_CalibrationTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "CalibrationTemp", 180.0 },
                    { "PACF_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PACF_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "ExtruderPeakCurrent", 2.0 },
                    { "PACF_GEN_VI_0.8_LoadLength", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "LoadLength", 100.0 },
                    { "PACF_GEN_VI_0.8_MaxExtruderCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "MaxExtruderCurrent", 1.5 },
                    { "PACF_GEN_VI_0.8_PurgeLength", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "PurgeLength", 30.0 },
                    { "PACF_GEN_VI_0.8_PurgeTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "PurgeTemp", 280.0 },
                    { "PACF_GEN_VI_0.8_PurgeVelocity", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "PurgeVelocity", 5.0 },
                    { "PACF_GEN_VI_0.8_StandbyTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "StandbyTemp", 192.0 },
                    { "PACF_GEN_VI_0.8_UnloadCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "UnloadCurrent", 1.5 },
                    { "PACF_GEN_VI_0.8_UnloadLength", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "UnloadLength", 100.0 },
                    { "PACF_GEN_VI_0.8_UnloadTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "UnloadTemp", 192.0 },
                    { "PACF_GEN_VI_0.8_UnloadVelocity", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "UnloadVelocity", 30.0 },
                    { "PACF_GEN_VI_0.8_VacuumIdleTime", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_VI_0.8_VacuumPrintingTime", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_VI_0.8_WipeTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "WipeTemp", 192.0 },
                    { "PCTG_GEN_VI_0.4_BrushTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "BrushTemp", 202.0 },
                    { "PCTG_GEN_VI_0.4_CalibrationTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "CalibrationTemp", 180.0 },
                    { "PCTG_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PCTG_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "ExtruderPeakCurrent", 2.0 },
                    { "PCTG_GEN_VI_0.4_LoadLength", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "LoadLength", 100.0 },
                    { "PCTG_GEN_VI_0.4_MaxExtruderCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "MaxExtruderCurrent", 1.5 },
                    { "PCTG_GEN_VI_0.4_PurgeLength", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "PurgeLength", 30.0 },
                    { "PCTG_GEN_VI_0.4_PurgeTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "PurgeTemp", 270.0 },
                    { "PCTG_GEN_VI_0.4_PurgeVelocity", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "PurgeVelocity", 3.0 },
                    { "PCTG_GEN_VI_0.4_StandbyTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "StandbyTemp", 202.0 },
                    { "PCTG_GEN_VI_0.4_UnloadCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "UnloadCurrent", 1.5 },
                    { "PCTG_GEN_VI_0.4_UnloadLength", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "UnloadLength", 100.0 },
                    { "PCTG_GEN_VI_0.4_UnloadTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "UnloadTemp", 202.0 },
                    { "PCTG_GEN_VI_0.4_UnloadVelocity", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "UnloadVelocity", 30.0 },
                    { "PCTG_GEN_VI_0.4_VacuumIdleTime", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "VacuumIdleTime", 80.0 },
                    { "PCTG_GEN_VI_0.4_VacuumPrintingTime", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "VacuumPrintingTime", 96.0 },
                    { "PCTG_GEN_VI_0.4_WipeTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "WipeTemp", 202.0 },
                    { "PCTG_GEN_VI_0.8_BrushTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "BrushTemp", 202.0 },
                    { "PCTG_GEN_VI_0.8_CalibrationTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "CalibrationTemp", 180.0 },
                    { "PCTG_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PCTG_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "ExtruderPeakCurrent", 2.0 },
                    { "PCTG_GEN_VI_0.8_LoadLength", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "LoadLength", 100.0 },
                    { "PCTG_GEN_VI_0.8_MaxExtruderCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "MaxExtruderCurrent", 1.5 },
                    { "PCTG_GEN_VI_0.8_PurgeLength", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "PurgeLength", 30.0 },
                    { "PCTG_GEN_VI_0.8_PurgeTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "PurgeTemp", 270.0 },
                    { "PCTG_GEN_VI_0.8_PurgeVelocity", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "PurgeVelocity", 5.0 },
                    { "PCTG_GEN_VI_0.8_StandbyTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "StandbyTemp", 202.0 },
                    { "PCTG_GEN_VI_0.8_UnloadCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "UnloadCurrent", 1.5 },
                    { "PCTG_GEN_VI_0.8_UnloadLength", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "UnloadLength", 100.0 },
                    { "PCTG_GEN_VI_0.8_UnloadTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "UnloadTemp", 202.0 },
                    { "PCTG_GEN_VI_0.8_UnloadVelocity", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "UnloadVelocity", 30.0 },
                    { "PCTG_GEN_VI_0.8_VacuumIdleTime", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "VacuumIdleTime", 80.0 },
                    { "PCTG_GEN_VI_0.8_VacuumPrintingTime", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "VacuumPrintingTime", 96.0 },
                    { "PCTG_GEN_VI_0.8_WipeTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "WipeTemp", 202.0 },
                    { "PET_CF_GEN_VI_0.4_BrushTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "BrushTemp", 233.0 },
                    { "PET_CF_GEN_VI_0.4_CalibrationTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "CalibrationTemp", 180.0 },
                    { "PET_CF_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "ExtruderContinousCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "ExtruderPeakCurrent", 2.0 },
                    { "PET_CF_GEN_VI_0.4_LoadLength", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "LoadLength", 150.0 },
                    { "PET_CF_GEN_VI_0.4_MaxExtruderCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "MaxExtruderCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.4_PurgeLength", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "PurgeLength", 50.0 },
                    { "PET_CF_GEN_VI_0.4_PurgeTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "PurgeTemp", 300.0 },
                    { "PET_CF_GEN_VI_0.4_PurgeVelocity", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "PurgeVelocity", 3.0 },
                    { "PET_CF_GEN_VI_0.4_StandbyTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "StandbyTemp", 180.0 },
                    { "PET_CF_GEN_VI_0.4_UnloadCurrent", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.4_UnloadLength", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadLength", 100.0 },
                    { "PET_CF_GEN_VI_0.4_UnloadTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadTemp", 255.0 },
                    { "PET_CF_GEN_VI_0.4_UnloadVelocity", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "UnloadVelocity", 5.0 },
                    { "PET_CF_GEN_VI_0.4_VacuumIdleTime", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "VacuumIdleTime", 50.0 },
                    { "PET_CF_GEN_VI_0.4_VacuumPrintingTime", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "VacuumPrintingTime", 90.0 },
                    { "PET_CF_GEN_VI_0.4_WipeTemp", new Guid("41439354-87d3-40f0-b586-dd173b51184a"), "WipeTemp", 250.0 },
                    { "PET_CF_GEN_VI_0.8_BrushTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "BrushTemp", 233.0 },
                    { "PET_CF_GEN_VI_0.8_CalibrationTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "CalibrationTemp", 180.0 },
                    { "PET_CF_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "ExtruderContinousCurrent", 1.0 },
                    { "PET_CF_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "ExtruderPeakCurrent", 2.0 },
                    { "PET_CF_GEN_VI_0.8_LoadLength", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "LoadLength", 150.0 },
                    { "PET_CF_GEN_VI_0.8_MaxExtruderCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "MaxExtruderCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.8_PurgeLength", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "PurgeLength", 50.0 },
                    { "PET_CF_GEN_VI_0.8_PurgeTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "PurgeTemp", 290.0 },
                    { "PET_CF_GEN_VI_0.8_PurgeVelocity", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "PurgeVelocity", 5.0 },
                    { "PET_CF_GEN_VI_0.8_StandbyTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "StandbyTemp", 180.0 },
                    { "PET_CF_GEN_VI_0.8_UnloadCurrent", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadCurrent", 1.5 },
                    { "PET_CF_GEN_VI_0.8_UnloadLength", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadLength", 100.0 },
                    { "PET_CF_GEN_VI_0.8_UnloadTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadTemp", 255.0 },
                    { "PET_CF_GEN_VI_0.8_UnloadVelocity", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "UnloadVelocity", 5.0 },
                    { "PET_CF_GEN_VI_0.8_VacuumIdleTime", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "VacuumIdleTime", 50.0 },
                    { "PET_CF_GEN_VI_0.8_VacuumPrintingTime", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "VacuumPrintingTime", 90.0 },
                    { "PET_CF_GEN_VI_0.8_WipeTemp", new Guid("47be0cbe-7267-47b0-b9a8-be20586e20f5"), "WipeTemp", 250.0 },
                    { "PLA_GEN_VI_0.4_BrushTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "BrushTemp", 178.0 },
                    { "PLA_GEN_VI_0.4_CalibrationTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "CalibrationTemp", 180.0 },
                    { "PLA_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PLA_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "ExtruderPeakCurrent", 2.0 },
                    { "PLA_GEN_VI_0.4_LoadLength", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "LoadLength", 100.0 },
                    { "PLA_GEN_VI_0.4_MaxExtruderCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "MaxExtruderCurrent", 1.5 },
                    { "PLA_GEN_VI_0.4_PurgeLength", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "PurgeLength", 30.0 },
                    { "PLA_GEN_VI_0.4_PurgeTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "PurgeTemp", 260.0 },
                    { "PLA_GEN_VI_0.4_PurgeVelocity", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "PurgeVelocity", 3.0 },
                    { "PLA_GEN_VI_0.4_StandbyTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "StandbyTemp", 178.0 },
                    { "PLA_GEN_VI_0.4_UnloadCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "UnloadCurrent", 1.5 },
                    { "PLA_GEN_VI_0.4_UnloadLength", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "UnloadLength", 100.0 },
                    { "PLA_GEN_VI_0.4_UnloadTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "UnloadTemp", 178.0 },
                    { "PLA_GEN_VI_0.4_UnloadVelocity", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "UnloadVelocity", 30.0 },
                    { "PLA_GEN_VI_0.4_VacuumIdleTime", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "VacuumIdleTime", 80.0 },
                    { "PLA_GEN_VI_0.4_VacuumPrintingTime", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "VacuumPrintingTime", 96.0 },
                    { "PLA_GEN_VI_0.4_WipeTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "WipeTemp", 178.0 },
                    { "PLA_GEN_VI_0.8_BrushTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "BrushTemp", 178.0 },
                    { "PLA_GEN_VI_0.8_CalibrationTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "CalibrationTemp", 180.0 },
                    { "PLA_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "ExtruderContinousCurrent", 0.69999999999999996 },
                    { "PLA_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "ExtruderPeakCurrent", 2.0 },
                    { "PLA_GEN_VI_0.8_LoadLength", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "LoadLength", 100.0 },
                    { "PLA_GEN_VI_0.8_MaxExtruderCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "MaxExtruderCurrent", 1.5 },
                    { "PLA_GEN_VI_0.8_PurgeLength", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "PurgeLength", 30.0 },
                    { "PLA_GEN_VI_0.8_PurgeTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "PurgeTemp", 260.0 },
                    { "PLA_GEN_VI_0.8_PurgeVelocity", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "PurgeVelocity", 5.0 },
                    { "PLA_GEN_VI_0.8_StandbyTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "StandbyTemp", 178.0 },
                    { "PLA_GEN_VI_0.8_UnloadCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "UnloadCurrent", 1.5 },
                    { "PLA_GEN_VI_0.8_UnloadLength", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "UnloadLength", 100.0 },
                    { "PLA_GEN_VI_0.8_UnloadTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "UnloadTemp", 178.0 },
                    { "PLA_GEN_VI_0.8_UnloadVelocity", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "UnloadVelocity", 30.0 },
                    { "PLA_GEN_VI_0.8_VacuumIdleTime", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "VacuumIdleTime", 80.0 },
                    { "PLA_GEN_VI_0.8_VacuumPrintingTime", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "VacuumPrintingTime", 96.0 },
                    { "PLA_GEN_VI_0.8_WipeTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "WipeTemp", 178.0 },
                    { "TPU_74D_GEN_VI_0.4_BrushTemp", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "BrushTemp", 210.0 },
                    { "TPU_74D_GEN_VI_0.4_CalibrationTemp", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "CalibrationTemp", 150.0 },
                    { "TPU_74D_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "ExtruderContinousCurrent", 1.5 },
                    { "TPU_74D_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "ExtruderPeakCurrent", 2.0 },
                    { "TPU_74D_GEN_VI_0.4_LoadLength", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "LoadLength", 150.0 },
                    { "TPU_74D_GEN_VI_0.4_MaxExtruderCurrent", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "MaxExtruderCurrent", 1.5 },
                    { "TPU_74D_GEN_VI_0.4_PurgeLength", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "PurgeLength", 50.0 },
                    { "TPU_74D_GEN_VI_0.4_PurgeTemp", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "PurgeTemp", 300.0 },
                    { "TPU_74D_GEN_VI_0.4_PurgeVelocity", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "PurgeVelocity", 3.0 },
                    { "TPU_74D_GEN_VI_0.4_StandbyTemp", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "StandbyTemp", 130.0 },
                    { "TPU_74D_GEN_VI_0.4_UnloadCurrent", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "UnloadCurrent", 1.5 },
                    { "TPU_74D_GEN_VI_0.4_UnloadLength", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "UnloadLength", 100.0 },
                    { "TPU_74D_GEN_VI_0.4_UnloadTemp", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "UnloadTemp", 200.0 },
                    { "TPU_74D_GEN_VI_0.4_UnloadVelocity", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "UnloadVelocity", 5.0 },
                    { "TPU_74D_GEN_VI_0.4_VacuumIdleTime", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "VacuumIdleTime", 50.0 },
                    { "TPU_74D_GEN_VI_0.4_VacuumPrintingTime", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "VacuumPrintingTime", 70.0 },
                    { "TPU_74D_GEN_VI_0.4_WipeTemp", new Guid("2476625d-b8c0-49bb-b615-b1b58afba045"), "WipeTemp", 220.0 },
                    { "TPU_74D_GEN_VI_0.8_BrushTemp", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "BrushTemp", 210.0 },
                    { "TPU_74D_GEN_VI_0.8_CalibrationTemp", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "CalibrationTemp", 150.0 },
                    { "TPU_74D_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "ExtruderContinousCurrent", 1.5 },
                    { "TPU_74D_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "ExtruderPeakCurrent", 2.0 },
                    { "TPU_74D_GEN_VI_0.8_LoadLength", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "LoadLength", 150.0 },
                    { "TPU_74D_GEN_VI_0.8_MaxExtruderCurrent", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "MaxExtruderCurrent", 1.5 },
                    { "TPU_74D_GEN_VI_0.8_PurgeLength", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "PurgeLength", 50.0 },
                    { "TPU_74D_GEN_VI_0.8_PurgeTemp", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "PurgeTemp", 280.0 },
                    { "TPU_74D_GEN_VI_0.8_PurgeVelocity", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "PurgeVelocity", 5.0 },
                    { "TPU_74D_GEN_VI_0.8_StandbyTemp", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "StandbyTemp", 130.0 },
                    { "TPU_74D_GEN_VI_0.8_UnloadCurrent", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "UnloadCurrent", 1.5 },
                    { "TPU_74D_GEN_VI_0.8_UnloadLength", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "UnloadLength", 100.0 },
                    { "TPU_74D_GEN_VI_0.8_UnloadTemp", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "UnloadTemp", 200.0 },
                    { "TPU_74D_GEN_VI_0.8_UnloadVelocity", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "UnloadVelocity", 5.0 },
                    { "TPU_74D_GEN_VI_0.8_VacuumIdleTime", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "VacuumIdleTime", 50.0 },
                    { "TPU_74D_GEN_VI_0.8_VacuumPrintingTime", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "VacuumPrintingTime", 70.0 },
                    { "TPU_74D_GEN_VI_0.8_WipeTemp", new Guid("702e20e4-2762-4c7e-8ea3-cf1302eb392b"), "WipeTemp", 220.0 }
                });
        }
    }
}
