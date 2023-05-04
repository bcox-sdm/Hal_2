using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialManagmentHeadSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HeadSetups",
                columns: new[] { "Id", "Description", "MaterialId", "Name", "NozzleId" },
                values: new object[,]
                {
                    { new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), null, "PLA", null, "GEN_VI_0.8" },
                    { new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), null, "PLA", null, "GEN_VI_0.4" },
                    { new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), null, "PCTG", null, "GEN_V_0.4" },
                    { new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), null, "HTN", null, "GEN_V_0.8" },
                    { new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), null, "HTN_CF", null, "GEN_VI_0.4" },
                    { new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), null, "PACF", null, "GEN_V_0.4" },
                    { new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), null, "PLA", null, "GEN_V_0.4" },
                    { new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), null, "PCTG", null, "GEN_VI_0.4" },
                    { new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), null, "PACF", null, "GEN_VI_0.4" },
                    { new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), null, "PLA", null, "GEN_V_0.8" },
                    { new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), null, "PACF", null, "GEN_VI_0.8" },
                    { new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), null, "PACF", null, "GEN_V_0.8" },
                    { new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), null, "HTN_CF", null, "GEN_V_0.8" },
                    { new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), null, "HTN", null, "GEN_VI_0.8" },
                    { new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), null, "HTN", null, "GEN_V_0.4" },
                    { new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), null, "PCTG", null, "GEN_VI_0.8" },
                    { new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), null, "HTN", null, "GEN_VI_0.4" },
                    { new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), null, "HTN_CF", null, "GEN_VI_0.8" },
                    { new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), null, "PCTG", null, "GEN_V_0.8" },
                    { new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), null, "HTN_CF", null, "GEN_V_0.4" }
                });

            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "HTN_CF_GEN_V_0.4_BrushTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "BrushTemp", 200.0 },
                    { "HTN_CF_GEN_V_0.4_CalibrationTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "CalibrationTemp", 100.0 },
                    { "HTN_CF_GEN_V_0.4_MaxExtruderCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_CF_GEN_V_0.4_PurgeLength", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "PurgeLength", 12.0 },
                    { "HTN_CF_GEN_V_0.4_PurgeTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "PurgeTemp", 280.0 },
                    { "HTN_CF_GEN_V_0.4_PurgeVelocity", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "PurgeVelocity", 5.0 },
                    { "HTN_CF_GEN_V_0.4_StandbyTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "StandbyTemp", 220.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "UnloadCurrent", 1.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "UnloadTemp", 220.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadVelocity", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "UnloadVelocity", 20.0 },
                    { "HTN_CF_GEN_V_0.4_WipeTemp", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "WipeTemp", 220.0 },
                    { "HTN_CF_GEN_V_0.8_BrushTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "BrushTemp", 200.0 },
                    { "HTN_CF_GEN_V_0.8_CalibrationTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "CalibrationTemp", 100.0 },
                    { "HTN_CF_GEN_V_0.8_MaxExtruderCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_CF_GEN_V_0.8_PurgeLength", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "PurgeLength", 12.0 },
                    { "HTN_CF_GEN_V_0.8_PurgeTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "PurgeTemp", 280.0 },
                    { "HTN_CF_GEN_V_0.8_PurgeVelocity", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "PurgeVelocity", 5.0 },
                    { "HTN_CF_GEN_V_0.8_StandbyTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "StandbyTemp", 220.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "UnloadCurrent", 1.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "UnloadTemp", 220.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadVelocity", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "UnloadVelocity", 20.0 },
                    { "HTN_CF_GEN_V_0.8_WipeTemp", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "WipeTemp", 220.0 },
                    { "HTN_CF_GEN_VI_0.4_BrushTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "BrushTemp", 200.0 },
                    { "HTN_CF_GEN_VI_0.4_CalibrationTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "CalibrationTemp", 100.0 },
                    { "HTN_CF_GEN_VI_0.4_MaxExtruderCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_CF_GEN_VI_0.4_PurgeLength", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "PurgeLength", 12.0 },
                    { "HTN_CF_GEN_VI_0.4_PurgeTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "PurgeTemp", 280.0 },
                    { "HTN_CF_GEN_VI_0.4_PurgeVelocity", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "PurgeVelocity", 5.0 },
                    { "HTN_CF_GEN_VI_0.4_StandbyTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "StandbyTemp", 220.0 },
                    { "HTN_CF_GEN_VI_0.4_UnloadCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "UnloadCurrent", 1.0 },
                    { "HTN_CF_GEN_VI_0.4_UnloadTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "UnloadTemp", 220.0 },
                    { "HTN_CF_GEN_VI_0.4_UnloadVelocity", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "UnloadVelocity", 20.0 },
                    { "HTN_CF_GEN_VI_0.4_WipeTemp", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "WipeTemp", 220.0 },
                    { "HTN_CF_GEN_VI_0.8_BrushTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "BrushTemp", 200.0 },
                    { "HTN_CF_GEN_VI_0.8_CalibrationTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "CalibrationTemp", 100.0 },
                    { "HTN_CF_GEN_VI_0.8_MaxExtruderCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_CF_GEN_VI_0.8_PurgeLength", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "PurgeLength", 12.0 },
                    { "HTN_CF_GEN_VI_0.8_PurgeTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "PurgeTemp", 280.0 },
                    { "HTN_CF_GEN_VI_0.8_PurgeVelocity", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "PurgeVelocity", 5.0 },
                    { "HTN_CF_GEN_VI_0.8_StandbyTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "StandbyTemp", 220.0 },
                    { "HTN_CF_GEN_VI_0.8_UnloadCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "UnloadCurrent", 1.0 },
                    { "HTN_CF_GEN_VI_0.8_UnloadTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "UnloadTemp", 220.0 },
                    { "HTN_CF_GEN_VI_0.8_UnloadVelocity", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "UnloadVelocity", 20.0 },
                    { "HTN_CF_GEN_VI_0.8_WipeTemp", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "WipeTemp", 220.0 },
                    { "HTN_GEN_V_0.4_BrushTemp", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "BrushTemp", 200.0 },
                    { "HTN_GEN_V_0.4_CalibrationTemp", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "CalibrationTemp", 100.0 },
                    { "HTN_GEN_V_0.4_MaxExtruderCurrent", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_GEN_V_0.4_PurgeLength", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "PurgeLength", 12.0 },
                    { "HTN_GEN_V_0.4_PurgeTemp", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "PurgeTemp", 280.0 },
                    { "HTN_GEN_V_0.4_PurgeVelocity", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "PurgeVelocity", 5.0 },
                    { "HTN_GEN_V_0.4_StandbyTemp", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "StandbyTemp", 220.0 },
                    { "HTN_GEN_V_0.4_UnloadCurrent", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "UnloadCurrent", 1.0 },
                    { "HTN_GEN_V_0.4_UnloadTemp", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "UnloadTemp", 220.0 },
                    { "HTN_GEN_V_0.4_UnloadVelocity", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "UnloadVelocity", 20.0 },
                    { "HTN_GEN_V_0.4_WipeTemp", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "WipeTemp", 220.0 },
                    { "HTN_GEN_V_0.8_BrushTemp", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "BrushTemp", 200.0 },
                    { "HTN_GEN_V_0.8_CalibrationTemp", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "CalibrationTemp", 100.0 },
                    { "HTN_GEN_V_0.8_MaxExtruderCurrent", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_GEN_V_0.8_PurgeLength", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "PurgeLength", 12.0 },
                    { "HTN_GEN_V_0.8_PurgeTemp", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "PurgeTemp", 280.0 },
                    { "HTN_GEN_V_0.8_PurgeVelocity", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "PurgeVelocity", 5.0 },
                    { "HTN_GEN_V_0.8_StandbyTemp", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "StandbyTemp", 220.0 },
                    { "HTN_GEN_V_0.8_UnloadCurrent", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "UnloadCurrent", 1.0 },
                    { "HTN_GEN_V_0.8_UnloadTemp", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "UnloadTemp", 220.0 },
                    { "HTN_GEN_V_0.8_UnloadVelocity", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "UnloadVelocity", 20.0 },
                    { "HTN_GEN_V_0.8_WipeTemp", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "WipeTemp", 220.0 },
                    { "HTN_GEN_VI_0.4_BrushTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "BrushTemp", 200.0 },
                    { "HTN_GEN_VI_0.4_CalibrationTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "CalibrationTemp", 100.0 },
                    { "HTN_GEN_VI_0.4_MaxExtruderCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_GEN_VI_0.4_PurgeLength", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "PurgeLength", 12.0 },
                    { "HTN_GEN_VI_0.4_PurgeTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "PurgeTemp", 280.0 },
                    { "HTN_GEN_VI_0.4_PurgeVelocity", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "PurgeVelocity", 5.0 },
                    { "HTN_GEN_VI_0.4_StandbyTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "StandbyTemp", 220.0 },
                    { "HTN_GEN_VI_0.4_UnloadCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "UnloadCurrent", 1.0 },
                    { "HTN_GEN_VI_0.4_UnloadTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "UnloadTemp", 220.0 },
                    { "HTN_GEN_VI_0.4_UnloadVelocity", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "UnloadVelocity", 20.0 },
                    { "HTN_GEN_VI_0.4_WipeTemp", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "WipeTemp", 220.0 },
                    { "HTN_GEN_VI_0.8_BrushTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "BrushTemp", 200.0 },
                    { "HTN_GEN_VI_0.8_CalibrationTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "CalibrationTemp", 100.0 },
                    { "HTN_GEN_VI_0.8_MaxExtruderCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "MaxExtruderCurrent", 3.0 },
                    { "HTN_GEN_VI_0.8_PurgeLength", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "PurgeLength", 12.0 },
                    { "HTN_GEN_VI_0.8_PurgeTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "PurgeTemp", 280.0 },
                    { "HTN_GEN_VI_0.8_PurgeVelocity", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "PurgeVelocity", 5.0 },
                    { "HTN_GEN_VI_0.8_StandbyTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "StandbyTemp", 220.0 },
                    { "HTN_GEN_VI_0.8_UnloadCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "UnloadCurrent", 1.0 },
                    { "HTN_GEN_VI_0.8_UnloadTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "UnloadTemp", 220.0 },
                    { "HTN_GEN_VI_0.8_UnloadVelocity", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "UnloadVelocity", 20.0 },
                    { "HTN_GEN_VI_0.8_WipeTemp", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "WipeTemp", 220.0 },
                    { "PACF_GEN_V_0.4_BrushTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "BrushTemp", 200.0 },
                    { "PACF_GEN_V_0.4_CalibrationTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "CalibrationTemp", 100.0 },
                    { "PACF_GEN_V_0.4_MaxExtruderCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "MaxExtruderCurrent", 3.0 },
                    { "PACF_GEN_V_0.4_PurgeLength", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "PurgeLength", 12.0 },
                    { "PACF_GEN_V_0.4_PurgeTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "PurgeTemp", 280.0 },
                    { "PACF_GEN_V_0.4_PurgeVelocity", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "PurgeVelocity", 5.0 },
                    { "PACF_GEN_V_0.4_StandbyTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "StandbyTemp", 220.0 },
                    { "PACF_GEN_V_0.4_UnloadCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "UnloadCurrent", 1.0 },
                    { "PACF_GEN_V_0.4_UnloadTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "UnloadTemp", 220.0 },
                    { "PACF_GEN_V_0.4_UnloadVelocity", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "UnloadVelocity", 20.0 },
                    { "PACF_GEN_V_0.4_WipeTemp", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "WipeTemp", 220.0 },
                    { "PACF_GEN_V_0.8_BrushTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "BrushTemp", 200.0 },
                    { "PACF_GEN_V_0.8_CalibrationTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "CalibrationTemp", 100.0 },
                    { "PACF_GEN_V_0.8_MaxExtruderCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "MaxExtruderCurrent", 3.0 },
                    { "PACF_GEN_V_0.8_PurgeLength", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "PurgeLength", 12.0 },
                    { "PACF_GEN_V_0.8_PurgeTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "PurgeTemp", 280.0 },
                    { "PACF_GEN_V_0.8_PurgeVelocity", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "PurgeVelocity", 5.0 },
                    { "PACF_GEN_V_0.8_StandbyTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "StandbyTemp", 220.0 },
                    { "PACF_GEN_V_0.8_UnloadCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "UnloadCurrent", 1.0 },
                    { "PACF_GEN_V_0.8_UnloadTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "UnloadTemp", 220.0 },
                    { "PACF_GEN_V_0.8_UnloadVelocity", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "UnloadVelocity", 20.0 },
                    { "PACF_GEN_V_0.8_WipeTemp", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "WipeTemp", 220.0 },
                    { "PACF_GEN_VI_0.4_BrushTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "BrushTemp", 200.0 },
                    { "PACF_GEN_VI_0.4_CalibrationTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "CalibrationTemp", 100.0 },
                    { "PACF_GEN_VI_0.4_MaxExtruderCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "MaxExtruderCurrent", 3.0 },
                    { "PACF_GEN_VI_0.4_PurgeLength", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "PurgeLength", 12.0 },
                    { "PACF_GEN_VI_0.4_PurgeTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "PurgeTemp", 280.0 },
                    { "PACF_GEN_VI_0.4_PurgeVelocity", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "PurgeVelocity", 5.0 },
                    { "PACF_GEN_VI_0.4_StandbyTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "StandbyTemp", 220.0 },
                    { "PACF_GEN_VI_0.4_UnloadCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "UnloadCurrent", 1.0 },
                    { "PACF_GEN_VI_0.4_UnloadTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "UnloadTemp", 220.0 },
                    { "PACF_GEN_VI_0.4_UnloadVelocity", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "UnloadVelocity", 20.0 },
                    { "PACF_GEN_VI_0.4_WipeTemp", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "WipeTemp", 220.0 },
                    { "PACF_GEN_VI_0.8_BrushTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "BrushTemp", 200.0 },
                    { "PACF_GEN_VI_0.8_CalibrationTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "CalibrationTemp", 100.0 },
                    { "PACF_GEN_VI_0.8_MaxExtruderCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "MaxExtruderCurrent", 3.0 },
                    { "PACF_GEN_VI_0.8_PurgeLength", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "PurgeLength", 12.0 },
                    { "PACF_GEN_VI_0.8_PurgeTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "PurgeTemp", 280.0 },
                    { "PACF_GEN_VI_0.8_PurgeVelocity", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "PurgeVelocity", 5.0 },
                    { "PACF_GEN_VI_0.8_StandbyTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "StandbyTemp", 220.0 },
                    { "PACF_GEN_VI_0.8_UnloadCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "UnloadCurrent", 1.0 },
                    { "PACF_GEN_VI_0.8_UnloadTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "UnloadTemp", 220.0 },
                    { "PACF_GEN_VI_0.8_UnloadVelocity", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "UnloadVelocity", 20.0 },
                    { "PACF_GEN_VI_0.8_WipeTemp", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "WipeTemp", 220.0 },
                    { "PCTG_GEN_V_0.4_BrushTemp", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "BrushTemp", 200.0 },
                    { "PCTG_GEN_V_0.4_CalibrationTemp", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "CalibrationTemp", 100.0 },
                    { "PCTG_GEN_V_0.4_MaxExtruderCurrent", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "MaxExtruderCurrent", 3.0 },
                    { "PCTG_GEN_V_0.4_PurgeLength", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "PurgeLength", 12.0 },
                    { "PCTG_GEN_V_0.4_PurgeTemp", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "PurgeTemp", 280.0 },
                    { "PCTG_GEN_V_0.4_PurgeVelocity", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "PurgeVelocity", 5.0 },
                    { "PCTG_GEN_V_0.4_StandbyTemp", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "StandbyTemp", 220.0 },
                    { "PCTG_GEN_V_0.4_UnloadCurrent", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "UnloadCurrent", 1.0 },
                    { "PCTG_GEN_V_0.4_UnloadTemp", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "UnloadTemp", 220.0 },
                    { "PCTG_GEN_V_0.4_UnloadVelocity", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "UnloadVelocity", 20.0 },
                    { "PCTG_GEN_V_0.4_WipeTemp", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "WipeTemp", 220.0 },
                    { "PCTG_GEN_V_0.8_BrushTemp", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "BrushTemp", 200.0 },
                    { "PCTG_GEN_V_0.8_CalibrationTemp", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "CalibrationTemp", 100.0 },
                    { "PCTG_GEN_V_0.8_MaxExtruderCurrent", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "MaxExtruderCurrent", 3.0 },
                    { "PCTG_GEN_V_0.8_PurgeLength", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "PurgeLength", 12.0 },
                    { "PCTG_GEN_V_0.8_PurgeTemp", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "PurgeTemp", 280.0 },
                    { "PCTG_GEN_V_0.8_PurgeVelocity", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "PurgeVelocity", 5.0 },
                    { "PCTG_GEN_V_0.8_StandbyTemp", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "StandbyTemp", 220.0 },
                    { "PCTG_GEN_V_0.8_UnloadCurrent", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "UnloadCurrent", 1.0 },
                    { "PCTG_GEN_V_0.8_UnloadTemp", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "UnloadTemp", 220.0 },
                    { "PCTG_GEN_V_0.8_UnloadVelocity", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "UnloadVelocity", 20.0 },
                    { "PCTG_GEN_V_0.8_WipeTemp", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "WipeTemp", 220.0 },
                    { "PCTG_GEN_VI_0.4_BrushTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "BrushTemp", 200.0 },
                    { "PCTG_GEN_VI_0.4_CalibrationTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "CalibrationTemp", 100.0 },
                    { "PCTG_GEN_VI_0.4_MaxExtruderCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "MaxExtruderCurrent", 3.0 },
                    { "PCTG_GEN_VI_0.4_PurgeLength", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "PurgeLength", 12.0 },
                    { "PCTG_GEN_VI_0.4_PurgeTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "PurgeTemp", 280.0 },
                    { "PCTG_GEN_VI_0.4_PurgeVelocity", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "PurgeVelocity", 5.0 },
                    { "PCTG_GEN_VI_0.4_StandbyTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "StandbyTemp", 220.0 },
                    { "PCTG_GEN_VI_0.4_UnloadCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "UnloadCurrent", 1.0 },
                    { "PCTG_GEN_VI_0.4_UnloadTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "UnloadTemp", 220.0 },
                    { "PCTG_GEN_VI_0.4_UnloadVelocity", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "UnloadVelocity", 20.0 },
                    { "PCTG_GEN_VI_0.4_WipeTemp", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "WipeTemp", 220.0 },
                    { "PCTG_GEN_VI_0.8_BrushTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "BrushTemp", 200.0 },
                    { "PCTG_GEN_VI_0.8_CalibrationTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "CalibrationTemp", 100.0 },
                    { "PCTG_GEN_VI_0.8_MaxExtruderCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "MaxExtruderCurrent", 3.0 },
                    { "PCTG_GEN_VI_0.8_PurgeLength", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "PurgeLength", 12.0 },
                    { "PCTG_GEN_VI_0.8_PurgeTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "PurgeTemp", 280.0 },
                    { "PCTG_GEN_VI_0.8_PurgeVelocity", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "PurgeVelocity", 5.0 },
                    { "PCTG_GEN_VI_0.8_StandbyTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "StandbyTemp", 220.0 },
                    { "PCTG_GEN_VI_0.8_UnloadCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "UnloadCurrent", 1.0 },
                    { "PCTG_GEN_VI_0.8_UnloadTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "UnloadTemp", 220.0 },
                    { "PCTG_GEN_VI_0.8_UnloadVelocity", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "UnloadVelocity", 20.0 },
                    { "PCTG_GEN_VI_0.8_WipeTemp", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "WipeTemp", 220.0 },
                    { "PLA_GEN_V_0.4_BrushTemp", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "BrushTemp", 200.0 },
                    { "PLA_GEN_V_0.4_CalibrationTemp", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "CalibrationTemp", 100.0 },
                    { "PLA_GEN_V_0.4_MaxExtruderCurrent", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "MaxExtruderCurrent", 3.0 },
                    { "PLA_GEN_V_0.4_PurgeLength", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "PurgeLength", 12.0 },
                    { "PLA_GEN_V_0.4_PurgeTemp", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "PurgeTemp", 280.0 },
                    { "PLA_GEN_V_0.4_PurgeVelocity", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "PurgeVelocity", 5.0 },
                    { "PLA_GEN_V_0.4_StandbyTemp", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "StandbyTemp", 220.0 },
                    { "PLA_GEN_V_0.4_UnloadCurrent", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "UnloadCurrent", 1.0 },
                    { "PLA_GEN_V_0.4_UnloadTemp", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "UnloadTemp", 220.0 },
                    { "PLA_GEN_V_0.4_UnloadVelocity", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "UnloadVelocity", 20.0 },
                    { "PLA_GEN_V_0.4_WipeTemp", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "WipeTemp", 220.0 },
                    { "PLA_GEN_V_0.8_BrushTemp", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "BrushTemp", 200.0 },
                    { "PLA_GEN_V_0.8_CalibrationTemp", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "CalibrationTemp", 100.0 },
                    { "PLA_GEN_V_0.8_MaxExtruderCurrent", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "MaxExtruderCurrent", 3.0 },
                    { "PLA_GEN_V_0.8_PurgeLength", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "PurgeLength", 12.0 },
                    { "PLA_GEN_V_0.8_PurgeTemp", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "PurgeTemp", 280.0 },
                    { "PLA_GEN_V_0.8_PurgeVelocity", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "PurgeVelocity", 5.0 },
                    { "PLA_GEN_V_0.8_StandbyTemp", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "StandbyTemp", 220.0 },
                    { "PLA_GEN_V_0.8_UnloadCurrent", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "UnloadCurrent", 1.0 },
                    { "PLA_GEN_V_0.8_UnloadTemp", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "UnloadTemp", 220.0 },
                    { "PLA_GEN_V_0.8_UnloadVelocity", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "UnloadVelocity", 20.0 },
                    { "PLA_GEN_V_0.8_WipeTemp", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "WipeTemp", 220.0 },
                    { "PLA_GEN_VI_0.4_BrushTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "BrushTemp", 200.0 },
                    { "PLA_GEN_VI_0.4_CalibrationTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "CalibrationTemp", 100.0 },
                    { "PLA_GEN_VI_0.4_MaxExtruderCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "MaxExtruderCurrent", 3.0 },
                    { "PLA_GEN_VI_0.4_PurgeLength", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "PurgeLength", 12.0 },
                    { "PLA_GEN_VI_0.4_PurgeTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "PurgeTemp", 280.0 },
                    { "PLA_GEN_VI_0.4_PurgeVelocity", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "PurgeVelocity", 5.0 },
                    { "PLA_GEN_VI_0.4_StandbyTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "StandbyTemp", 220.0 },
                    { "PLA_GEN_VI_0.4_UnloadCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "UnloadCurrent", 1.0 },
                    { "PLA_GEN_VI_0.4_UnloadTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "UnloadTemp", 220.0 },
                    { "PLA_GEN_VI_0.4_UnloadVelocity", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "UnloadVelocity", 20.0 },
                    { "PLA_GEN_VI_0.4_WipeTemp", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "WipeTemp", 220.0 },
                    { "PLA_GEN_VI_0.8_BrushTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "BrushTemp", 200.0 },
                    { "PLA_GEN_VI_0.8_CalibrationTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "CalibrationTemp", 100.0 },
                    { "PLA_GEN_VI_0.8_MaxExtruderCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "MaxExtruderCurrent", 3.0 },
                    { "PLA_GEN_VI_0.8_PurgeLength", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "PurgeLength", 12.0 },
                    { "PLA_GEN_VI_0.8_PurgeTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "PurgeTemp", 280.0 },
                    { "PLA_GEN_VI_0.8_PurgeVelocity", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "PurgeVelocity", 5.0 },
                    { "PLA_GEN_VI_0.8_StandbyTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "StandbyTemp", 220.0 },
                    { "PLA_GEN_VI_0.8_UnloadCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "UnloadCurrent", 1.0 },
                    { "PLA_GEN_VI_0.8_UnloadTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "UnloadTemp", 220.0 },
                    { "PLA_GEN_VI_0.8_UnloadVelocity", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "UnloadVelocity", 20.0 },
                    { "PLA_GEN_VI_0.8_WipeTemp", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "WipeTemp", 220.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                keyValue: "HTN_CF_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.4_UnloadVelocity");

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
                keyValue: "HTN_CF_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_UnloadVelocity");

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
                keyValue: "HTN_CF_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.4_UnloadVelocity");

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
                keyValue: "HTN_CF_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_WipeTemp");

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
                keyValue: "HTN_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.4_UnloadVelocity");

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
                keyValue: "HTN_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_WipeTemp");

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
                keyValue: "PACF_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.4_UnloadVelocity");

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
                keyValue: "PACF_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_WipeTemp");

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
                keyValue: "PACF_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.4_UnloadVelocity");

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
                keyValue: "PACF_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_WipeTemp");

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
                keyValue: "PCTG_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.4_UnloadVelocity");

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
                keyValue: "PCTG_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_WipeTemp");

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
                keyValue: "PLA_GEN_VI_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.4_UnloadVelocity");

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
                keyValue: "PLA_GEN_VI_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_WipeTemp");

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
                keyValue: new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"));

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
                keyValue: new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("7983e86b-202a-4673-8dbe-287185544e0f"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"));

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
                keyValue: new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"));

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
                keyValue: new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"));
        }
    }
}
