using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class Add_PA_CF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.5);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 210.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 120.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 210.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 120.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 220.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 120.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 120.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Name", "Description" },
                values: new object[] { "PA_CF", "PA_CF" });

            migrationBuilder.InsertData(
                table: "BedSetups",
                columns: new[] { "Id", "BedTypeId", "Description", "MaterialId", "Name" },
                values: new object[] { new Guid("d40d5701-d83b-40c0-ae81-59935ed97280"), "PEI_F", "", "PA_CF", "PA_CF" });

            migrationBuilder.InsertData(
                table: "ChamberSetups",
                columns: new[] { "Id", "MaterialId" },
                values: new object[] { new Guid("923c556c-0803-4d9b-9435-8bcff340a45d"), "PA_CF" });

            migrationBuilder.InsertData(
                table: "HeadSetups",
                columns: new[] { "Id", "Description", "MaterialId", "Name", "NozzleId" },
                values: new object[,]
                {
                    { new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), null, "PA_CF", null, "GEN_V_0.8" },
                    { new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), null, "PA_CF", null, "GEN_V_0.4" }
                });

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PA_CF-AnnealingTemp", new Guid("d40d5701-d83b-40c0-ae81-59935ed97280"), "AnnealingTemp", 20.0 },
                    { "PA_CF-PreHeatTemp", new Guid("d40d5701-d83b-40c0-ae81-59935ed97280"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetupParameters",
                columns: new[] { "Id_Combination", "ChamberSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PA_CF-AnnealingTemp", new Guid("923c556c-0803-4d9b-9435-8bcff340a45d"), "AnnealingTemp", 20.0 },
                    { "PA_CF-PreHeatTemp", new Guid("923c556c-0803-4d9b-9435-8bcff340a45d"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "PA_CF_GEN_V_0.4_BrushTemp", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "BrushTemp", 250.0 },
                    { "PA_CF_GEN_V_0.4_CalibrationTemp", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "CalibrationTemp", 180.0 },
                    { "PA_CF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "ExtruderContinousCurrent", 1.5 },
                    { "PA_CF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "ExtruderPeakCurrent", 2.0 },
                    { "PA_CF_GEN_V_0.4_LoadLength", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "LoadLength", 150.0 },
                    { "PA_CF_GEN_V_0.4_MaxExtruderCurrent", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "MaxExtruderCurrent", 1.5 },
                    { "PA_CF_GEN_V_0.4_PurgeLength", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "PurgeLength", 50.0 },
                    { "PA_CF_GEN_V_0.4_PurgeTemp", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "PurgeTemp", 300.0 },
                    { "PA_CF_GEN_V_0.4_PurgeVelocity", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "PurgeVelocity", 3.0 },
                    { "PA_CF_GEN_V_0.4_StandbyTemp", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "StandbyTemp", 180.0 },
                    { "PA_CF_GEN_V_0.4_UnloadCurrent", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "UnloadCurrent", 1.5 },
                    { "PA_CF_GEN_V_0.4_UnloadLength", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "UnloadLength", 100.0 },
                    { "PA_CF_GEN_V_0.4_UnloadTemp", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "UnloadTemp", 255.0 },
                    { "PA_CF_GEN_V_0.4_UnloadVelocity", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "UnloadVelocity", 5.0 },
                    { "PA_CF_GEN_V_0.4_VacuumIdleTime", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "VacuumIdleTime", 50.0 },
                    { "PA_CF_GEN_V_0.4_VacuumPrintingTime", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "VacuumPrintingTime", 80.0 },
                    { "PA_CF_GEN_V_0.4_WipeTemp", new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"), "WipeTemp", 260.0 },
                    { "PA_CF_GEN_V_0.8_BrushTemp", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "BrushTemp", 250.0 },
                    { "PA_CF_GEN_V_0.8_CalibrationTemp", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "CalibrationTemp", 180.0 },
                    { "PA_CF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "ExtruderContinousCurrent", 1.5 },
                    { "PA_CF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "ExtruderPeakCurrent", 2.0 },
                    { "PA_CF_GEN_V_0.8_LoadLength", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "LoadLength", 150.0 },
                    { "PA_CF_GEN_V_0.8_MaxExtruderCurrent", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "MaxExtruderCurrent", 1.5 },
                    { "PA_CF_GEN_V_0.8_PurgeLength", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "PurgeLength", 50.0 },
                    { "PA_CF_GEN_V_0.8_PurgeTemp", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "PurgeTemp", 290.0 },
                    { "PA_CF_GEN_V_0.8_PurgeVelocity", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "PurgeVelocity", 5.0 },
                    { "PA_CF_GEN_V_0.8_StandbyTemp", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "StandbyTemp", 180.0 },
                    { "PA_CF_GEN_V_0.8_UnloadCurrent", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "UnloadCurrent", 1.5 },
                    { "PA_CF_GEN_V_0.8_UnloadLength", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "UnloadLength", 100.0 },
                    { "PA_CF_GEN_V_0.8_UnloadTemp", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "UnloadTemp", 255.0 },
                    { "PA_CF_GEN_V_0.8_UnloadVelocity", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "UnloadVelocity", 5.0 },
                    { "PA_CF_GEN_V_0.8_VacuumIdleTime", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "VacuumIdleTime", 50.0 },
                    { "PA_CF_GEN_V_0.8_VacuumPrintingTime", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "VacuumPrintingTime", 80.0 },
                    { "PA_CF_GEN_V_0.8_WipeTemp", new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"), "WipeTemp", 260.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("d40d5701-d83b-40c0-ae81-59935ed97280"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("923c556c-0803-4d9b-9435-8bcff340a45d"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("a1982589-f423-4e46-8bc5-ae427dedd3c6"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("e93feb4b-a234-4f23-9767-a8f7780558f3"));

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PA_CF");

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 5.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_WipeTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_BrushTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_ExtruderContinousCurrent",
                column: "Value",
                value: 1.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 5.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 233.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 90.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 90.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_BrushTemp",
                column: "Value",
                value: 250.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 180.0);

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
                keyValue: "PLA_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 180.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_WipeTemp",
                column: "Value",
                value: 260.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.4_CalibrationTemp",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 70.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_CalibrationTemp",
                column: "Value",
                value: 150.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 70.0);
        }
    }
}
