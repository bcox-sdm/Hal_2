using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMaterialsAndParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CFF-AnnealingTemp");

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[] { "PET_CF-AnnealingTemp", new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"), "AnnealingTemp", 20.0 });

            migrationBuilder.UpdateData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51"),
                column: "BedTypeId",
                value: "PEI_F");

            migrationBuilder.UpdateData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("863e7d9e-f156-41b5-a79c-04b7b97b4aed"),
                column: "BedTypeId",
                value: "PEI_P");

            migrationBuilder.UpdateData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"),
                column: "BedTypeId",
                value: "PEI_F");

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_PurgeTemp",
                column: "Value",
                value: 410.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_PurgeVelocity",
                column: "Value",
                value: 5.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 410.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 350.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 315.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 10.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 270.0);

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
                keyValue: "HTN_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 235.0);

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
                keyValue: "PA_CF_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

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
                keyValue: "PCTG_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 270.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 240.0);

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
                keyValue: "PET_CF_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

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
                keyValue: "TPU_74D_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 96.0);

            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Name", "Description" },
                values: new object[,]
                {
                    { "9085 Support", "9085 Support" },
                    { "ABS", "ABS" },
                    { "Altitude", "Altitude" },
                    { "HIPS", "HIPS" },
                    { "HTN_CF", "HTN_CF" },
                    { "PEEK", "PEEK" },
                    { "PEKK", "PEKK" },
                    { "PPSCF", "PPSCF" },
                    { "S10", "S10" },
                    { "TPU_58D_AS", "TPU_58D_AS" },
                    { "TPU_95A", "TPU_95A" },
                    { "VXL 90", "VXL 90" }
                });

            migrationBuilder.InsertData(
                table: "BedSetups",
                columns: new[] { "Id", "BedTypeId", "Description", "MaterialId", "Name" },
                values: new object[,]
                {
                    { new Guid("04697725-c477-4cc9-a476-1d5e6e1dec9e"), "PEI_F", "", "VXL 90", "VXL 90" },
                    { new Guid("3000c8df-fd8d-4000-b24d-bad5e07fea8a"), "PEI_F", "", "Altitude", "Altitude" },
                    { new Guid("34a09868-8323-4b6e-8817-6e9b12c9eb7f"), "PEI_F", "", "TPU_58D_AS", "TPU_58D_AS" },
                    { new Guid("6264c47e-5ecb-4727-bf8e-73ea6f180775"), "PEI_F", "", "S10", "S10" },
                    { new Guid("71e917e9-60ba-413e-ad06-780b8befe66a"), "PEI_F", "", "ABS", "ABS" },
                    { new Guid("79744c42-f545-4abe-9923-af99d6c6d0d0"), "PEI_F", "", "TPU_95A", "TPU_95A" },
                    { new Guid("8805ff5f-53ba-443d-9694-31a236337aa1"), "PEI_F", "", "HIPS", "HIPS" },
                    { new Guid("890d420a-53e6-42af-8855-e1de4afc3f30"), "PEI_F", "", "HTN_CF", "HTN_CF" },
                    { new Guid("8c3f001a-a051-4468-8663-fc381fe7c417"), "PEI_F", "", "PEEK", "PEEK" },
                    { new Guid("a8de505c-9ae6-4656-828b-bdcf9034d195"), "PEI_F", "", "PEKK", "PEKK" },
                    { new Guid("cb634572-f3fa-47cc-9c7b-e53f59791cab"), "PEI_F", "", "PPSCF", "PPSCF" },
                    { new Guid("d70f828b-e8f6-4dff-bce6-3e119d17fa46"), "PEI_F", "", "9085 Support", "9085 Support" }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetups",
                columns: new[] { "Id", "MaterialId" },
                values: new object[,]
                {
                    { new Guid("39f0f288-7c88-474c-8cbb-5bc84f62bb06"), "TPU_58D_AS" },
                    { new Guid("3d76ea8f-b1af-4982-abd6-d97be6151c6a"), "ABS" },
                    { new Guid("3f766b26-7059-4f4c-8c41-3d96c518fefd"), "PEEK" },
                    { new Guid("596596f7-82ab-49d2-854a-fa89f51274b9"), "PEKK" },
                    { new Guid("5ab274e9-c295-4772-9d52-b80b186ed137"), "TPU_95A" },
                    { new Guid("7268b146-59c3-494d-82c1-9de90e4ab8d0"), "HTN_CF" },
                    { new Guid("7919c150-9665-4cb2-8875-3a7cf2b6d57b"), "PPSCF" },
                    { new Guid("80747805-d578-4c60-92eb-923e705f9a8e"), "HIPS" },
                    { new Guid("8143a7c7-288b-42e7-9fa9-dccc191a0131"), "S10" },
                    { new Guid("a14a8fbc-5d3e-4706-88c9-326e00730df2"), "VXL 90" },
                    { new Guid("b1e43779-884c-4001-b42b-391338e91aff"), "9085 Support" },
                    { new Guid("c333b730-76f4-4f03-9347-f303cce359a6"), "Altitude" }
                });

            migrationBuilder.InsertData(
                table: "HeadSetups",
                columns: new[] { "Id", "Description", "MaterialId", "Name", "NozzleId" },
                values: new object[,]
                {
                    { new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), null, "ABS", null, "GEN_V_0.4" },
                    { new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), null, "HTN_CF", null, "GEN_V_0.8" },
                    { new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), null, "9085 Support", null, "GEN_V_0.8" },
                    { new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), null, "ABS", null, "GEN_V_0.8" },
                    { new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), null, "S10", null, "GEN_V_0.8" },
                    { new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), null, "Altitude", null, "GEN_V_0.8" },
                    { new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), null, "TPU_58D_AS", null, "GEN_V_0.4" },
                    { new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), null, "TPU_95A", null, "GEN_V_0.4" },
                    { new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), null, "HIPS", null, "GEN_V_0.4" },
                    { new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), null, "Altitude", null, "GEN_V_0.4" },
                    { new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), null, "PPSCF", null, "GEN_V_0.4" },
                    { new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), null, "PPSCF", null, "GEN_V_0.8" },
                    { new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), null, "VXL 90", null, "GEN_V_0.4" },
                    { new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), null, "VXL 90", null, "GEN_V_0.8" },
                    { new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), null, "PEEK", null, "GEN_V_0.4" },
                    { new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), null, "TPU_95A", null, "GEN_V_0.8" },
                    { new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), null, "PEKK", null, "GEN_V_0.4" },
                    { new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), null, "HTN_CF", null, "GEN_V_0.4" },
                    { new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), null, "9085 Support", null, "GEN_V_0.4" },
                    { new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), null, "HIPS", null, "GEN_V_0.8" },
                    { new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), null, "S10", null, "GEN_V_0.4" },
                    { new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), null, "PEKK", null, "GEN_V_0.8" },
                    { new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), null, "TPU_58D_AS", null, "GEN_V_0.8" },
                    { new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), null, "PEEK", null, "GEN_V_0.8" }
                });

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "9085 Support-AnnealingTemp", new Guid("d70f828b-e8f6-4dff-bce6-3e119d17fa46"), "AnnealingTemp", 20.0 },
                    { "9085 Support-PreHeatTemp", new Guid("d70f828b-e8f6-4dff-bce6-3e119d17fa46"), "PreHeatTemp", 80.0 },
                    { "ABS-AnnealingTemp", new Guid("71e917e9-60ba-413e-ad06-780b8befe66a"), "AnnealingTemp", 20.0 },
                    { "ABS-PreHeatTemp", new Guid("71e917e9-60ba-413e-ad06-780b8befe66a"), "PreHeatTemp", 80.0 },
                    { "Altitude-AnnealingTemp", new Guid("3000c8df-fd8d-4000-b24d-bad5e07fea8a"), "AnnealingTemp", 20.0 },
                    { "Altitude-PreHeatTemp", new Guid("3000c8df-fd8d-4000-b24d-bad5e07fea8a"), "PreHeatTemp", 80.0 },
                    { "HIPS-AnnealingTemp", new Guid("8805ff5f-53ba-443d-9694-31a236337aa1"), "AnnealingTemp", 20.0 },
                    { "HIPS-PreHeatTemp", new Guid("8805ff5f-53ba-443d-9694-31a236337aa1"), "PreHeatTemp", 80.0 },
                    { "HTN_CF-AnnealingTemp", new Guid("890d420a-53e6-42af-8855-e1de4afc3f30"), "AnnealingTemp", 20.0 },
                    { "HTN_CF-PreHeatTemp", new Guid("890d420a-53e6-42af-8855-e1de4afc3f30"), "PreHeatTemp", 80.0 },
                    { "PEEK-AnnealingTemp", new Guid("8c3f001a-a051-4468-8663-fc381fe7c417"), "AnnealingTemp", 20.0 },
                    { "PEEK-PreHeatTemp", new Guid("8c3f001a-a051-4468-8663-fc381fe7c417"), "PreHeatTemp", 80.0 },
                    { "PEKK-AnnealingTemp", new Guid("a8de505c-9ae6-4656-828b-bdcf9034d195"), "AnnealingTemp", 20.0 },
                    { "PEKK-PreHeatTemp", new Guid("a8de505c-9ae6-4656-828b-bdcf9034d195"), "PreHeatTemp", 80.0 },
                    { "PPSCF-AnnealingTemp", new Guid("cb634572-f3fa-47cc-9c7b-e53f59791cab"), "AnnealingTemp", 20.0 },
                    { "PPSCF-PreHeatTemp", new Guid("cb634572-f3fa-47cc-9c7b-e53f59791cab"), "PreHeatTemp", 80.0 },
                    { "S10-AnnealingTemp", new Guid("6264c47e-5ecb-4727-bf8e-73ea6f180775"), "AnnealingTemp", 20.0 },
                    { "S10-PreHeatTemp", new Guid("6264c47e-5ecb-4727-bf8e-73ea6f180775"), "PreHeatTemp", 80.0 },
                    { "TPU_58D_AS-AnnealingTemp", new Guid("34a09868-8323-4b6e-8817-6e9b12c9eb7f"), "AnnealingTemp", 20.0 },
                    { "TPU_58D_AS-PreHeatTemp", new Guid("34a09868-8323-4b6e-8817-6e9b12c9eb7f"), "PreHeatTemp", 80.0 },
                    { "TPU_95A-AnnealingTemp", new Guid("79744c42-f545-4abe-9923-af99d6c6d0d0"), "AnnealingTemp", 20.0 },
                    { "TPU_95A-PreHeatTemp", new Guid("79744c42-f545-4abe-9923-af99d6c6d0d0"), "PreHeatTemp", 80.0 },
                    { "VXL 90-AnnealingTemp", new Guid("04697725-c477-4cc9-a476-1d5e6e1dec9e"), "AnnealingTemp", 20.0 },
                    { "VXL 90-PreHeatTemp", new Guid("04697725-c477-4cc9-a476-1d5e6e1dec9e"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "ChamberSetupParameters",
                columns: new[] { "Id_Combination", "ChamberSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "9085 Support-AnnealingTemp", new Guid("b1e43779-884c-4001-b42b-391338e91aff"), "AnnealingTemp", 20.0 },
                    { "9085 Support-PreHeatTemp", new Guid("b1e43779-884c-4001-b42b-391338e91aff"), "PreHeatTemp", 80.0 },
                    { "ABS-AnnealingTemp", new Guid("3d76ea8f-b1af-4982-abd6-d97be6151c6a"), "AnnealingTemp", 20.0 },
                    { "ABS-PreHeatTemp", new Guid("3d76ea8f-b1af-4982-abd6-d97be6151c6a"), "PreHeatTemp", 80.0 },
                    { "Altitude-AnnealingTemp", new Guid("c333b730-76f4-4f03-9347-f303cce359a6"), "AnnealingTemp", 20.0 },
                    { "Altitude-PreHeatTemp", new Guid("c333b730-76f4-4f03-9347-f303cce359a6"), "PreHeatTemp", 80.0 },
                    { "HIPS-AnnealingTemp", new Guid("80747805-d578-4c60-92eb-923e705f9a8e"), "AnnealingTemp", 20.0 },
                    { "HIPS-PreHeatTemp", new Guid("80747805-d578-4c60-92eb-923e705f9a8e"), "PreHeatTemp", 80.0 },
                    { "HTN_CF-AnnealingTemp", new Guid("7268b146-59c3-494d-82c1-9de90e4ab8d0"), "AnnealingTemp", 20.0 },
                    { "HTN_CF-PreHeatTemp", new Guid("7268b146-59c3-494d-82c1-9de90e4ab8d0"), "PreHeatTemp", 80.0 },
                    { "PEEK-AnnealingTemp", new Guid("3f766b26-7059-4f4c-8c41-3d96c518fefd"), "AnnealingTemp", 20.0 },
                    { "PEEK-PreHeatTemp", new Guid("3f766b26-7059-4f4c-8c41-3d96c518fefd"), "PreHeatTemp", 80.0 },
                    { "PEKK-AnnealingTemp", new Guid("596596f7-82ab-49d2-854a-fa89f51274b9"), "AnnealingTemp", 20.0 },
                    { "PEKK-PreHeatTemp", new Guid("596596f7-82ab-49d2-854a-fa89f51274b9"), "PreHeatTemp", 80.0 },
                    { "PPSCF-AnnealingTemp", new Guid("7919c150-9665-4cb2-8875-3a7cf2b6d57b"), "AnnealingTemp", 20.0 },
                    { "PPSCF-PreHeatTemp", new Guid("7919c150-9665-4cb2-8875-3a7cf2b6d57b"), "PreHeatTemp", 80.0 },
                    { "S10-AnnealingTemp", new Guid("8143a7c7-288b-42e7-9fa9-dccc191a0131"), "AnnealingTemp", 20.0 },
                    { "S10-PreHeatTemp", new Guid("8143a7c7-288b-42e7-9fa9-dccc191a0131"), "PreHeatTemp", 80.0 },
                    { "TPU_58D_AS-AnnealingTemp", new Guid("39f0f288-7c88-474c-8cbb-5bc84f62bb06"), "AnnealingTemp", 20.0 },
                    { "TPU_58D_AS-PreHeatTemp", new Guid("39f0f288-7c88-474c-8cbb-5bc84f62bb06"), "PreHeatTemp", 80.0 },
                    { "TPU_95A-AnnealingTemp", new Guid("5ab274e9-c295-4772-9d52-b80b186ed137"), "AnnealingTemp", 20.0 },
                    { "TPU_95A-PreHeatTemp", new Guid("5ab274e9-c295-4772-9d52-b80b186ed137"), "PreHeatTemp", 80.0 },
                    { "VXL 90-AnnealingTemp", new Guid("a14a8fbc-5d3e-4706-88c9-326e00730df2"), "AnnealingTemp", 20.0 },
                    { "VXL 90-PreHeatTemp", new Guid("a14a8fbc-5d3e-4706-88c9-326e00730df2"), "PreHeatTemp", 80.0 }
                });

            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "9085 Support_GEN_V_0.4_BrushTemp", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "BrushTemp", 280.0 },
                    { "9085 Support_GEN_V_0.4_CalibrationTemp", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "CalibrationTemp", 180.0 },
                    { "9085 Support_GEN_V_0.4_ExtruderContinousCurrent", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "ExtruderContinousCurrent", 1.5 },
                    { "9085 Support_GEN_V_0.4_ExtruderPeakCurrent", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "ExtruderPeakCurrent", 2.0 },
                    { "9085 Support_GEN_V_0.4_LoadLength", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "LoadLength", 150.0 },
                    { "9085 Support_GEN_V_0.4_MaxExtruderCurrent", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "MaxExtruderCurrent", 1.5 },
                    { "9085 Support_GEN_V_0.4_PurgeLength", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "PurgeLength", 50.0 },
                    { "9085 Support_GEN_V_0.4_PurgeTemp", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "PurgeTemp", 410.0 },
                    { "9085 Support_GEN_V_0.4_PurgeVelocity", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "PurgeVelocity", 5.0 },
                    { "9085 Support_GEN_V_0.4_StandbyTemp", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "StandbyTemp", 180.0 },
                    { "9085 Support_GEN_V_0.4_UnloadCurrent", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "UnloadCurrent", 1.5 },
                    { "9085 Support_GEN_V_0.4_UnloadLength", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "UnloadLength", 100.0 },
                    { "9085 Support_GEN_V_0.4_UnloadTemp", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "UnloadTemp", 410.0 },
                    { "9085 Support_GEN_V_0.4_UnloadVelocity", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "UnloadVelocity", 10.0 },
                    { "9085 Support_GEN_V_0.4_VacuumIdleTime", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "VacuumIdleTime", 80.0 },
                    { "9085 Support_GEN_V_0.4_VacuumPrintingTime", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "VacuumPrintingTime", 96.0 },
                    { "9085 Support_GEN_V_0.4_WipeTemp", new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"), "WipeTemp", 290.0 },
                    { "9085 Support_GEN_V_0.8_BrushTemp", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "BrushTemp", 280.0 },
                    { "9085 Support_GEN_V_0.8_CalibrationTemp", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "CalibrationTemp", 180.0 },
                    { "9085 Support_GEN_V_0.8_ExtruderContinousCurrent", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "ExtruderContinousCurrent", 1.5 },
                    { "9085 Support_GEN_V_0.8_ExtruderPeakCurrent", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "ExtruderPeakCurrent", 2.0 },
                    { "9085 Support_GEN_V_0.8_LoadLength", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "LoadLength", 150.0 },
                    { "9085 Support_GEN_V_0.8_MaxExtruderCurrent", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "MaxExtruderCurrent", 1.5 },
                    { "9085 Support_GEN_V_0.8_PurgeLength", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "PurgeLength", 50.0 },
                    { "9085 Support_GEN_V_0.8_PurgeTemp", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "PurgeTemp", 350.0 },
                    { "9085 Support_GEN_V_0.8_PurgeVelocity", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "PurgeVelocity", 5.0 },
                    { "9085 Support_GEN_V_0.8_StandbyTemp", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "StandbyTemp", 180.0 },
                    { "9085 Support_GEN_V_0.8_UnloadCurrent", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "UnloadCurrent", 1.5 },
                    { "9085 Support_GEN_V_0.8_UnloadLength", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "UnloadLength", 100.0 },
                    { "9085 Support_GEN_V_0.8_UnloadTemp", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "UnloadTemp", 315.0 },
                    { "9085 Support_GEN_V_0.8_UnloadVelocity", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "UnloadVelocity", 10.0 },
                    { "9085 Support_GEN_V_0.8_VacuumIdleTime", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "VacuumIdleTime", 80.0 },
                    { "9085 Support_GEN_V_0.8_VacuumPrintingTime", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "VacuumPrintingTime", 96.0 },
                    { "9085 Support_GEN_V_0.8_WipeTemp", new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"), "WipeTemp", 290.0 },
                    { "ABS_GEN_V_0.4_BrushTemp", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "BrushTemp", 250.0 },
                    { "ABS_GEN_V_0.4_CalibrationTemp", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "CalibrationTemp", 150.0 },
                    { "ABS_GEN_V_0.4_ExtruderContinousCurrent", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "ExtruderContinousCurrent", 1.5 },
                    { "ABS_GEN_V_0.4_ExtruderPeakCurrent", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "ExtruderPeakCurrent", 2.0 },
                    { "ABS_GEN_V_0.4_LoadLength", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "LoadLength", 150.0 },
                    { "ABS_GEN_V_0.4_MaxExtruderCurrent", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "MaxExtruderCurrent", 1.5 },
                    { "ABS_GEN_V_0.4_PurgeLength", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "PurgeLength", 50.0 },
                    { "ABS_GEN_V_0.4_PurgeTemp", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "PurgeTemp", 280.0 },
                    { "ABS_GEN_V_0.4_PurgeVelocity", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "PurgeVelocity", 3.0 },
                    { "ABS_GEN_V_0.4_StandbyTemp", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "StandbyTemp", 160.0 },
                    { "ABS_GEN_V_0.4_UnloadCurrent", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "UnloadCurrent", 1.5 },
                    { "ABS_GEN_V_0.4_UnloadLength", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "UnloadLength", 100.0 },
                    { "ABS_GEN_V_0.4_UnloadTemp", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "UnloadTemp", 200.0 },
                    { "ABS_GEN_V_0.4_UnloadVelocity", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "UnloadVelocity", 10.0 },
                    { "ABS_GEN_V_0.4_VacuumIdleTime", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "VacuumIdleTime", 80.0 },
                    { "ABS_GEN_V_0.4_VacuumPrintingTime", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "VacuumPrintingTime", 96.0 },
                    { "ABS_GEN_V_0.4_WipeTemp", new Guid("0229e195-370a-41c9-9e47-462c17587bf8"), "WipeTemp", 260.0 },
                    { "ABS_GEN_V_0.8_BrushTemp", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "BrushTemp", 250.0 },
                    { "ABS_GEN_V_0.8_CalibrationTemp", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "CalibrationTemp", 150.0 },
                    { "ABS_GEN_V_0.8_ExtruderContinousCurrent", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "ExtruderContinousCurrent", 1.5 },
                    { "ABS_GEN_V_0.8_ExtruderPeakCurrent", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "ExtruderPeakCurrent", 2.0 },
                    { "ABS_GEN_V_0.8_LoadLength", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "LoadLength", 150.0 },
                    { "ABS_GEN_V_0.8_MaxExtruderCurrent", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "MaxExtruderCurrent", 1.5 },
                    { "ABS_GEN_V_0.8_PurgeLength", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "PurgeLength", 50.0 },
                    { "ABS_GEN_V_0.8_PurgeTemp", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "PurgeTemp", 270.0 },
                    { "ABS_GEN_V_0.8_PurgeVelocity", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "PurgeVelocity", 5.0 },
                    { "ABS_GEN_V_0.8_StandbyTemp", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "StandbyTemp", 160.0 },
                    { "ABS_GEN_V_0.8_UnloadCurrent", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "UnloadCurrent", 1.5 },
                    { "ABS_GEN_V_0.8_UnloadLength", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "UnloadLength", 100.0 },
                    { "ABS_GEN_V_0.8_UnloadTemp", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "UnloadTemp", 200.0 },
                    { "ABS_GEN_V_0.8_UnloadVelocity", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "UnloadVelocity", 10.0 },
                    { "ABS_GEN_V_0.8_VacuumIdleTime", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "VacuumIdleTime", 80.0 },
                    { "ABS_GEN_V_0.8_VacuumPrintingTime", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "VacuumPrintingTime", 96.0 },
                    { "ABS_GEN_V_0.8_WipeTemp", new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"), "WipeTemp", 260.0 },
                    { "Altitude_GEN_V_0.4_BrushTemp", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "BrushTemp", 250.0 },
                    { "Altitude_GEN_V_0.4_CalibrationTemp", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "CalibrationTemp", 150.0 },
                    { "Altitude_GEN_V_0.4_ExtruderContinousCurrent", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "ExtruderContinousCurrent", 1.5 },
                    { "Altitude_GEN_V_0.4_ExtruderPeakCurrent", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "ExtruderPeakCurrent", 2.0 },
                    { "Altitude_GEN_V_0.4_LoadLength", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "LoadLength", 150.0 },
                    { "Altitude_GEN_V_0.4_MaxExtruderCurrent", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "MaxExtruderCurrent", 1.5 },
                    { "Altitude_GEN_V_0.4_PurgeLength", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "PurgeLength", 50.0 },
                    { "Altitude_GEN_V_0.4_PurgeTemp", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "PurgeTemp", 300.0 },
                    { "Altitude_GEN_V_0.4_PurgeVelocity", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "PurgeVelocity", 3.0 },
                    { "Altitude_GEN_V_0.4_StandbyTemp", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "StandbyTemp", 160.0 },
                    { "Altitude_GEN_V_0.4_UnloadCurrent", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "UnloadCurrent", 1.5 },
                    { "Altitude_GEN_V_0.4_UnloadLength", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "UnloadLength", 100.0 },
                    { "Altitude_GEN_V_0.4_UnloadTemp", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "UnloadTemp", 260.0 },
                    { "Altitude_GEN_V_0.4_UnloadVelocity", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "UnloadVelocity", 10.0 },
                    { "Altitude_GEN_V_0.4_VacuumIdleTime", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "VacuumIdleTime", 80.0 },
                    { "Altitude_GEN_V_0.4_VacuumPrintingTime", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "VacuumPrintingTime", 96.0 },
                    { "Altitude_GEN_V_0.4_WipeTemp", new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"), "WipeTemp", 260.0 },
                    { "Altitude_GEN_V_0.8_BrushTemp", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "BrushTemp", 250.0 },
                    { "Altitude_GEN_V_0.8_CalibrationTemp", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "CalibrationTemp", 150.0 },
                    { "Altitude_GEN_V_0.8_ExtruderContinousCurrent", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "ExtruderContinousCurrent", 1.5 },
                    { "Altitude_GEN_V_0.8_ExtruderPeakCurrent", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "ExtruderPeakCurrent", 2.0 },
                    { "Altitude_GEN_V_0.8_LoadLength", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "LoadLength", 150.0 },
                    { "Altitude_GEN_V_0.8_MaxExtruderCurrent", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "MaxExtruderCurrent", 1.5 },
                    { "Altitude_GEN_V_0.8_PurgeLength", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "PurgeLength", 50.0 },
                    { "Altitude_GEN_V_0.8_PurgeTemp", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "PurgeTemp", 300.0 },
                    { "Altitude_GEN_V_0.8_PurgeVelocity", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "PurgeVelocity", 5.0 },
                    { "Altitude_GEN_V_0.8_StandbyTemp", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "StandbyTemp", 160.0 },
                    { "Altitude_GEN_V_0.8_UnloadCurrent", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "UnloadCurrent", 1.5 },
                    { "Altitude_GEN_V_0.8_UnloadLength", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "UnloadLength", 100.0 },
                    { "Altitude_GEN_V_0.8_UnloadTemp", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "UnloadTemp", 260.0 },
                    { "Altitude_GEN_V_0.8_UnloadVelocity", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "UnloadVelocity", 10.0 },
                    { "Altitude_GEN_V_0.8_VacuumIdleTime", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "VacuumIdleTime", 80.0 },
                    { "Altitude_GEN_V_0.8_VacuumPrintingTime", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "VacuumPrintingTime", 96.0 },
                    { "Altitude_GEN_V_0.8_WipeTemp", new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"), "WipeTemp", 260.0 },
                    { "HIPS_GEN_V_0.4_BrushTemp", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "BrushTemp", 250.0 },
                    { "HIPS_GEN_V_0.4_CalibrationTemp", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "CalibrationTemp", 150.0 },
                    { "HIPS_GEN_V_0.4_ExtruderContinousCurrent", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "ExtruderContinousCurrent", 1.5 },
                    { "HIPS_GEN_V_0.4_ExtruderPeakCurrent", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "ExtruderPeakCurrent", 2.0 },
                    { "HIPS_GEN_V_0.4_LoadLength", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "LoadLength", 150.0 },
                    { "HIPS_GEN_V_0.4_MaxExtruderCurrent", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "MaxExtruderCurrent", 1.5 },
                    { "HIPS_GEN_V_0.4_PurgeLength", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "PurgeLength", 50.0 },
                    { "HIPS_GEN_V_0.4_PurgeTemp", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "PurgeTemp", 290.0 },
                    { "HIPS_GEN_V_0.4_PurgeVelocity", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "PurgeVelocity", 3.0 },
                    { "HIPS_GEN_V_0.4_StandbyTemp", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "StandbyTemp", 160.0 },
                    { "HIPS_GEN_V_0.4_UnloadCurrent", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "UnloadCurrent", 1.5 },
                    { "HIPS_GEN_V_0.4_UnloadLength", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "UnloadLength", 100.0 },
                    { "HIPS_GEN_V_0.4_UnloadTemp", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "UnloadTemp", 250.0 },
                    { "HIPS_GEN_V_0.4_UnloadVelocity", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "UnloadVelocity", 10.0 },
                    { "HIPS_GEN_V_0.4_VacuumIdleTime", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "VacuumIdleTime", 80.0 },
                    { "HIPS_GEN_V_0.4_VacuumPrintingTime", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "VacuumPrintingTime", 96.0 },
                    { "HIPS_GEN_V_0.4_WipeTemp", new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"), "WipeTemp", 260.0 },
                    { "HIPS_GEN_V_0.8_BrushTemp", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "BrushTemp", 250.0 },
                    { "HIPS_GEN_V_0.8_CalibrationTemp", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "CalibrationTemp", 150.0 },
                    { "HIPS_GEN_V_0.8_ExtruderContinousCurrent", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "ExtruderContinousCurrent", 1.5 },
                    { "HIPS_GEN_V_0.8_ExtruderPeakCurrent", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "ExtruderPeakCurrent", 2.0 },
                    { "HIPS_GEN_V_0.8_LoadLength", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "LoadLength", 150.0 },
                    { "HIPS_GEN_V_0.8_MaxExtruderCurrent", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "MaxExtruderCurrent", 1.5 },
                    { "HIPS_GEN_V_0.8_PurgeLength", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "PurgeLength", 50.0 },
                    { "HIPS_GEN_V_0.8_PurgeTemp", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "PurgeTemp", 270.0 },
                    { "HIPS_GEN_V_0.8_PurgeVelocity", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "PurgeVelocity", 5.0 },
                    { "HIPS_GEN_V_0.8_StandbyTemp", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "StandbyTemp", 160.0 },
                    { "HIPS_GEN_V_0.8_UnloadCurrent", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "UnloadCurrent", 1.5 },
                    { "HIPS_GEN_V_0.8_UnloadLength", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "UnloadLength", 100.0 },
                    { "HIPS_GEN_V_0.8_UnloadTemp", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "UnloadTemp", 240.0 },
                    { "HIPS_GEN_V_0.8_UnloadVelocity", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "UnloadVelocity", 10.0 },
                    { "HIPS_GEN_V_0.8_VacuumIdleTime", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "VacuumIdleTime", 80.0 },
                    { "HIPS_GEN_V_0.8_VacuumPrintingTime", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "VacuumPrintingTime", 96.0 },
                    { "HIPS_GEN_V_0.8_WipeTemp", new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"), "WipeTemp", 260.0 },
                    { "HTN_CF_GEN_V_0.4_BrushTemp", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "BrushTemp", 250.0 },
                    { "HTN_CF_GEN_V_0.4_CalibrationTemp", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "CalibrationTemp", 180.0 },
                    { "HTN_CF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "ExtruderContinousCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_CF_GEN_V_0.4_LoadLength", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "LoadLength", 150.0 },
                    { "HTN_CF_GEN_V_0.4_MaxExtruderCurrent", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.4_PurgeLength", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "PurgeLength", 50.0 },
                    { "HTN_CF_GEN_V_0.4_PurgeTemp", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "PurgeTemp", 290.0 },
                    { "HTN_CF_GEN_V_0.4_PurgeVelocity", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "PurgeVelocity", 3.0 },
                    { "HTN_CF_GEN_V_0.4_StandbyTemp", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "StandbyTemp", 180.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadCurrent", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "UnloadCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.4_UnloadLength", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "UnloadLength", 100.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadTemp", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "UnloadTemp", 270.0 },
                    { "HTN_CF_GEN_V_0.4_UnloadVelocity", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "UnloadVelocity", 10.0 },
                    { "HTN_CF_GEN_V_0.4_VacuumIdleTime", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_V_0.4_VacuumPrintingTime", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_V_0.4_WipeTemp", new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"), "WipeTemp", 260.0 },
                    { "HTN_CF_GEN_V_0.8_BrushTemp", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "BrushTemp", 250.0 },
                    { "HTN_CF_GEN_V_0.8_CalibrationTemp", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "CalibrationTemp", 180.0 },
                    { "HTN_CF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "ExtruderContinousCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "ExtruderPeakCurrent", 2.0 },
                    { "HTN_CF_GEN_V_0.8_LoadLength", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "LoadLength", 150.0 },
                    { "HTN_CF_GEN_V_0.8_MaxExtruderCurrent", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "MaxExtruderCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.8_PurgeLength", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "PurgeLength", 50.0 },
                    { "HTN_CF_GEN_V_0.8_PurgeTemp", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "PurgeTemp", 280.0 },
                    { "HTN_CF_GEN_V_0.8_PurgeVelocity", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "PurgeVelocity", 5.0 },
                    { "HTN_CF_GEN_V_0.8_StandbyTemp", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "StandbyTemp", 180.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadCurrent", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "UnloadCurrent", 1.5 },
                    { "HTN_CF_GEN_V_0.8_UnloadLength", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "UnloadLength", 100.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadTemp", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "UnloadTemp", 235.0 },
                    { "HTN_CF_GEN_V_0.8_UnloadVelocity", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "UnloadVelocity", 10.0 },
                    { "HTN_CF_GEN_V_0.8_VacuumIdleTime", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_V_0.8_VacuumPrintingTime", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_V_0.8_WipeTemp", new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"), "WipeTemp", 260.0 },
                    { "PEEK_GEN_V_0.4_BrushTemp", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "BrushTemp", 280.0 },
                    { "PEEK_GEN_V_0.4_CalibrationTemp", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "CalibrationTemp", 180.0 },
                    { "PEEK_GEN_V_0.4_ExtruderContinousCurrent", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "ExtruderContinousCurrent", 1.5 },
                    { "PEEK_GEN_V_0.4_ExtruderPeakCurrent", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "ExtruderPeakCurrent", 2.0 },
                    { "PEEK_GEN_V_0.4_LoadLength", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "LoadLength", 150.0 },
                    { "PEEK_GEN_V_0.4_MaxExtruderCurrent", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "MaxExtruderCurrent", 1.5 },
                    { "PEEK_GEN_V_0.4_PurgeLength", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "PurgeLength", 50.0 },
                    { "PEEK_GEN_V_0.4_PurgeTemp", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "PurgeTemp", 490.0 },
                    { "PEEK_GEN_V_0.4_PurgeVelocity", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "PurgeVelocity", 5.0 },
                    { "PEEK_GEN_V_0.4_StandbyTemp", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "StandbyTemp", 180.0 },
                    { "PEEK_GEN_V_0.4_UnloadCurrent", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "UnloadCurrent", 1.5 },
                    { "PEEK_GEN_V_0.4_UnloadLength", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "UnloadLength", 100.0 },
                    { "PEEK_GEN_V_0.4_UnloadTemp", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "UnloadTemp", 300.0 },
                    { "PEEK_GEN_V_0.4_UnloadVelocity", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "UnloadVelocity", 10.0 },
                    { "PEEK_GEN_V_0.4_VacuumIdleTime", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "VacuumIdleTime", 80.0 },
                    { "PEEK_GEN_V_0.4_VacuumPrintingTime", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "VacuumPrintingTime", 96.0 },
                    { "PEEK_GEN_V_0.4_WipeTemp", new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"), "WipeTemp", 290.0 },
                    { "PEEK_GEN_V_0.8_BrushTemp", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "BrushTemp", 280.0 },
                    { "PEEK_GEN_V_0.8_CalibrationTemp", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "CalibrationTemp", 180.0 },
                    { "PEEK_GEN_V_0.8_ExtruderContinousCurrent", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "ExtruderContinousCurrent", 1.5 },
                    { "PEEK_GEN_V_0.8_ExtruderPeakCurrent", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "ExtruderPeakCurrent", 2.0 },
                    { "PEEK_GEN_V_0.8_LoadLength", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "LoadLength", 150.0 },
                    { "PEEK_GEN_V_0.8_MaxExtruderCurrent", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "MaxExtruderCurrent", 1.5 },
                    { "PEEK_GEN_V_0.8_PurgeLength", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "PurgeLength", 50.0 },
                    { "PEEK_GEN_V_0.8_PurgeTemp", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "PurgeTemp", 440.0 },
                    { "PEEK_GEN_V_0.8_PurgeVelocity", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "PurgeVelocity", 5.0 },
                    { "PEEK_GEN_V_0.8_StandbyTemp", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "StandbyTemp", 180.0 },
                    { "PEEK_GEN_V_0.8_UnloadCurrent", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "UnloadCurrent", 1.5 },
                    { "PEEK_GEN_V_0.8_UnloadLength", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "UnloadLength", 100.0 },
                    { "PEEK_GEN_V_0.8_UnloadTemp", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "UnloadTemp", 300.0 },
                    { "PEEK_GEN_V_0.8_UnloadVelocity", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "UnloadVelocity", 10.0 },
                    { "PEEK_GEN_V_0.8_VacuumIdleTime", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "VacuumIdleTime", 80.0 },
                    { "PEEK_GEN_V_0.8_VacuumPrintingTime", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "VacuumPrintingTime", 96.0 },
                    { "PEEK_GEN_V_0.8_WipeTemp", new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"), "WipeTemp", 290.0 },
                    { "PEKK_GEN_V_0.4_BrushTemp", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "BrushTemp", 280.0 },
                    { "PEKK_GEN_V_0.4_CalibrationTemp", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "CalibrationTemp", 180.0 },
                    { "PEKK_GEN_V_0.4_ExtruderContinousCurrent", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "ExtruderContinousCurrent", 1.5 },
                    { "PEKK_GEN_V_0.4_ExtruderPeakCurrent", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "ExtruderPeakCurrent", 2.0 },
                    { "PEKK_GEN_V_0.4_LoadLength", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "LoadLength", 150.0 },
                    { "PEKK_GEN_V_0.4_MaxExtruderCurrent", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "MaxExtruderCurrent", 1.5 },
                    { "PEKK_GEN_V_0.4_PurgeLength", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "PurgeLength", 50.0 },
                    { "PEKK_GEN_V_0.4_PurgeTemp", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "PurgeTemp", 445.0 },
                    { "PEKK_GEN_V_0.4_PurgeVelocity", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "PurgeVelocity", 5.0 },
                    { "PEKK_GEN_V_0.4_StandbyTemp", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "StandbyTemp", 180.0 },
                    { "PEKK_GEN_V_0.4_UnloadCurrent", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "UnloadCurrent", 1.5 },
                    { "PEKK_GEN_V_0.4_UnloadLength", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "UnloadLength", 100.0 },
                    { "PEKK_GEN_V_0.4_UnloadTemp", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "UnloadTemp", 300.0 },
                    { "PEKK_GEN_V_0.4_UnloadVelocity", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "UnloadVelocity", 10.0 },
                    { "PEKK_GEN_V_0.4_VacuumIdleTime", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "VacuumIdleTime", 80.0 },
                    { "PEKK_GEN_V_0.4_VacuumPrintingTime", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "VacuumPrintingTime", 96.0 },
                    { "PEKK_GEN_V_0.4_WipeTemp", new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"), "WipeTemp", 290.0 },
                    { "PEKK_GEN_V_0.8_BrushTemp", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "BrushTemp", 280.0 },
                    { "PEKK_GEN_V_0.8_CalibrationTemp", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "CalibrationTemp", 180.0 },
                    { "PEKK_GEN_V_0.8_ExtruderContinousCurrent", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "ExtruderContinousCurrent", 1.5 },
                    { "PEKK_GEN_V_0.8_ExtruderPeakCurrent", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "ExtruderPeakCurrent", 2.0 },
                    { "PEKK_GEN_V_0.8_LoadLength", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "LoadLength", 150.0 },
                    { "PEKK_GEN_V_0.8_MaxExtruderCurrent", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "MaxExtruderCurrent", 1.5 },
                    { "PEKK_GEN_V_0.8_PurgeLength", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "PurgeLength", 50.0 },
                    { "PEKK_GEN_V_0.8_PurgeTemp", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "PurgeTemp", 400.0 },
                    { "PEKK_GEN_V_0.8_PurgeVelocity", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "PurgeVelocity", 5.0 },
                    { "PEKK_GEN_V_0.8_StandbyTemp", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "StandbyTemp", 180.0 },
                    { "PEKK_GEN_V_0.8_UnloadCurrent", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "UnloadCurrent", 1.5 },
                    { "PEKK_GEN_V_0.8_UnloadLength", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "UnloadLength", 100.0 },
                    { "PEKK_GEN_V_0.8_UnloadTemp", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "UnloadTemp", 300.0 },
                    { "PEKK_GEN_V_0.8_UnloadVelocity", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "UnloadVelocity", 10.0 },
                    { "PEKK_GEN_V_0.8_VacuumIdleTime", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "VacuumIdleTime", 80.0 },
                    { "PEKK_GEN_V_0.8_VacuumPrintingTime", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "VacuumPrintingTime", 96.0 },
                    { "PEKK_GEN_V_0.8_WipeTemp", new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"), "WipeTemp", 290.0 },
                    { "PPSCF_GEN_V_0.4_BrushTemp", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "BrushTemp", 250.0 },
                    { "PPSCF_GEN_V_0.4_CalibrationTemp", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "CalibrationTemp", 150.0 },
                    { "PPSCF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "ExtruderContinousCurrent", 1.5 },
                    { "PPSCF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "ExtruderPeakCurrent", 2.0 },
                    { "PPSCF_GEN_V_0.4_LoadLength", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "LoadLength", 150.0 },
                    { "PPSCF_GEN_V_0.4_MaxExtruderCurrent", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "MaxExtruderCurrent", 1.5 },
                    { "PPSCF_GEN_V_0.4_PurgeLength", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "PurgeLength", 50.0 },
                    { "PPSCF_GEN_V_0.4_PurgeTemp", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "PurgeTemp", 330.0 },
                    { "PPSCF_GEN_V_0.4_PurgeVelocity", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "PurgeVelocity", 3.0 },
                    { "PPSCF_GEN_V_0.4_StandbyTemp", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "StandbyTemp", 160.0 },
                    { "PPSCF_GEN_V_0.4_UnloadCurrent", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "UnloadCurrent", 1.5 },
                    { "PPSCF_GEN_V_0.4_UnloadLength", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "UnloadLength", 100.0 },
                    { "PPSCF_GEN_V_0.4_UnloadTemp", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "UnloadTemp", 260.0 },
                    { "PPSCF_GEN_V_0.4_UnloadVelocity", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "UnloadVelocity", 10.0 },
                    { "PPSCF_GEN_V_0.4_VacuumIdleTime", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "VacuumIdleTime", 80.0 },
                    { "PPSCF_GEN_V_0.4_VacuumPrintingTime", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "VacuumPrintingTime", 96.0 },
                    { "PPSCF_GEN_V_0.4_WipeTemp", new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"), "WipeTemp", 260.0 },
                    { "PPSCF_GEN_V_0.8_BrushTemp", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "BrushTemp", 250.0 },
                    { "PPSCF_GEN_V_0.8_CalibrationTemp", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "CalibrationTemp", 150.0 },
                    { "PPSCF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "ExtruderContinousCurrent", 1.5 },
                    { "PPSCF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "ExtruderPeakCurrent", 2.0 },
                    { "PPSCF_GEN_V_0.8_LoadLength", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "LoadLength", 150.0 },
                    { "PPSCF_GEN_V_0.8_MaxExtruderCurrent", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "MaxExtruderCurrent", 1.5 },
                    { "PPSCF_GEN_V_0.8_PurgeLength", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "PurgeLength", 50.0 },
                    { "PPSCF_GEN_V_0.8_PurgeTemp", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "PurgeTemp", 385.0 },
                    { "PPSCF_GEN_V_0.8_PurgeVelocity", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "PurgeVelocity", 5.0 },
                    { "PPSCF_GEN_V_0.8_StandbyTemp", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "StandbyTemp", 160.0 },
                    { "PPSCF_GEN_V_0.8_UnloadCurrent", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "UnloadCurrent", 1.5 },
                    { "PPSCF_GEN_V_0.8_UnloadLength", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "UnloadLength", 100.0 },
                    { "PPSCF_GEN_V_0.8_UnloadTemp", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "UnloadTemp", 260.0 },
                    { "PPSCF_GEN_V_0.8_UnloadVelocity", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "UnloadVelocity", 10.0 },
                    { "PPSCF_GEN_V_0.8_VacuumIdleTime", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "VacuumIdleTime", 80.0 },
                    { "PPSCF_GEN_V_0.8_VacuumPrintingTime", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "VacuumPrintingTime", 96.0 },
                    { "PPSCF_GEN_V_0.8_WipeTemp", new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"), "WipeTemp", 260.0 },
                    { "S10_GEN_V_0.4_BrushTemp", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "BrushTemp", 250.0 },
                    { "S10_GEN_V_0.4_CalibrationTemp", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "CalibrationTemp", 150.0 },
                    { "S10_GEN_V_0.4_ExtruderContinousCurrent", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "ExtruderContinousCurrent", 1.5 },
                    { "S10_GEN_V_0.4_ExtruderPeakCurrent", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "ExtruderPeakCurrent", 2.0 },
                    { "S10_GEN_V_0.4_LoadLength", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "LoadLength", 150.0 },
                    { "S10_GEN_V_0.4_MaxExtruderCurrent", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "MaxExtruderCurrent", 1.5 },
                    { "S10_GEN_V_0.4_PurgeLength", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "PurgeLength", 50.0 },
                    { "S10_GEN_V_0.4_PurgeTemp", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "PurgeTemp", 265.0 },
                    { "S10_GEN_V_0.4_PurgeVelocity", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "PurgeVelocity", 3.0 },
                    { "S10_GEN_V_0.4_StandbyTemp", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "StandbyTemp", 160.0 },
                    { "S10_GEN_V_0.4_UnloadCurrent", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "UnloadCurrent", 1.5 },
                    { "S10_GEN_V_0.4_UnloadLength", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "UnloadLength", 100.0 },
                    { "S10_GEN_V_0.4_UnloadTemp", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "UnloadTemp", 200.0 },
                    { "S10_GEN_V_0.4_UnloadVelocity", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "UnloadVelocity", 10.0 },
                    { "S10_GEN_V_0.4_VacuumIdleTime", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "VacuumIdleTime", 80.0 },
                    { "S10_GEN_V_0.4_VacuumPrintingTime", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "VacuumPrintingTime", 96.0 },
                    { "S10_GEN_V_0.4_WipeTemp", new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"), "WipeTemp", 260.0 },
                    { "S10_GEN_V_0.8_BrushTemp", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "BrushTemp", 250.0 },
                    { "S10_GEN_V_0.8_CalibrationTemp", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "CalibrationTemp", 150.0 },
                    { "S10_GEN_V_0.8_ExtruderContinousCurrent", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "ExtruderContinousCurrent", 1.5 },
                    { "S10_GEN_V_0.8_ExtruderPeakCurrent", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "ExtruderPeakCurrent", 2.0 },
                    { "S10_GEN_V_0.8_LoadLength", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "LoadLength", 150.0 },
                    { "S10_GEN_V_0.8_MaxExtruderCurrent", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "MaxExtruderCurrent", 1.5 },
                    { "S10_GEN_V_0.8_PurgeLength", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "PurgeLength", 50.0 },
                    { "S10_GEN_V_0.8_PurgeTemp", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "PurgeTemp", 265.0 },
                    { "S10_GEN_V_0.8_PurgeVelocity", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "PurgeVelocity", 5.0 },
                    { "S10_GEN_V_0.8_StandbyTemp", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "StandbyTemp", 160.0 },
                    { "S10_GEN_V_0.8_UnloadCurrent", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "UnloadCurrent", 1.5 },
                    { "S10_GEN_V_0.8_UnloadLength", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "UnloadLength", 100.0 },
                    { "S10_GEN_V_0.8_UnloadTemp", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "UnloadTemp", 200.0 },
                    { "S10_GEN_V_0.8_UnloadVelocity", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "UnloadVelocity", 10.0 },
                    { "S10_GEN_V_0.8_VacuumIdleTime", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "VacuumIdleTime", 80.0 },
                    { "S10_GEN_V_0.8_VacuumPrintingTime", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "VacuumPrintingTime", 96.0 },
                    { "S10_GEN_V_0.8_WipeTemp", new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"), "WipeTemp", 260.0 },
                    { "TPU_58D_AS_GEN_V_0.4_BrushTemp", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "BrushTemp", 210.0 },
                    { "TPU_58D_AS_GEN_V_0.4_CalibrationTemp", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "CalibrationTemp", 120.0 },
                    { "TPU_58D_AS_GEN_V_0.4_ExtruderContinousCurrent", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "ExtruderContinousCurrent", 1.5 },
                    { "TPU_58D_AS_GEN_V_0.4_ExtruderPeakCurrent", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "ExtruderPeakCurrent", 2.0 },
                    { "TPU_58D_AS_GEN_V_0.4_LoadLength", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "LoadLength", 150.0 },
                    { "TPU_58D_AS_GEN_V_0.4_MaxExtruderCurrent", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "MaxExtruderCurrent", 1.5 },
                    { "TPU_58D_AS_GEN_V_0.4_PurgeLength", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "PurgeLength", 50.0 },
                    { "TPU_58D_AS_GEN_V_0.4_PurgeTemp", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "PurgeTemp", 300.0 },
                    { "TPU_58D_AS_GEN_V_0.4_PurgeVelocity", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "PurgeVelocity", 3.0 },
                    { "TPU_58D_AS_GEN_V_0.4_StandbyTemp", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "StandbyTemp", 130.0 },
                    { "TPU_58D_AS_GEN_V_0.4_UnloadCurrent", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "UnloadCurrent", 1.5 },
                    { "TPU_58D_AS_GEN_V_0.4_UnloadLength", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "UnloadLength", 100.0 },
                    { "TPU_58D_AS_GEN_V_0.4_UnloadTemp", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "UnloadTemp", 200.0 },
                    { "TPU_58D_AS_GEN_V_0.4_UnloadVelocity", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "UnloadVelocity", 5.0 },
                    { "TPU_58D_AS_GEN_V_0.4_VacuumIdleTime", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "VacuumIdleTime", 80.0 },
                    { "TPU_58D_AS_GEN_V_0.4_VacuumPrintingTime", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "VacuumPrintingTime", 96.0 },
                    { "TPU_58D_AS_GEN_V_0.4_WipeTemp", new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"), "WipeTemp", 220.0 },
                    { "TPU_58D_AS_GEN_V_0.8_BrushTemp", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "BrushTemp", 210.0 },
                    { "TPU_58D_AS_GEN_V_0.8_CalibrationTemp", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "CalibrationTemp", 120.0 },
                    { "TPU_58D_AS_GEN_V_0.8_ExtruderContinousCurrent", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "ExtruderContinousCurrent", 1.5 },
                    { "TPU_58D_AS_GEN_V_0.8_ExtruderPeakCurrent", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "ExtruderPeakCurrent", 2.0 },
                    { "TPU_58D_AS_GEN_V_0.8_LoadLength", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "LoadLength", 150.0 },
                    { "TPU_58D_AS_GEN_V_0.8_MaxExtruderCurrent", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "MaxExtruderCurrent", 1.5 },
                    { "TPU_58D_AS_GEN_V_0.8_PurgeLength", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "PurgeLength", 50.0 },
                    { "TPU_58D_AS_GEN_V_0.8_PurgeTemp", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "PurgeTemp", 280.0 },
                    { "TPU_58D_AS_GEN_V_0.8_PurgeVelocity", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "PurgeVelocity", 5.0 },
                    { "TPU_58D_AS_GEN_V_0.8_StandbyTemp", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "StandbyTemp", 130.0 },
                    { "TPU_58D_AS_GEN_V_0.8_UnloadCurrent", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "UnloadCurrent", 1.5 },
                    { "TPU_58D_AS_GEN_V_0.8_UnloadLength", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "UnloadLength", 100.0 },
                    { "TPU_58D_AS_GEN_V_0.8_UnloadTemp", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "UnloadTemp", 200.0 },
                    { "TPU_58D_AS_GEN_V_0.8_UnloadVelocity", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "UnloadVelocity", 5.0 },
                    { "TPU_58D_AS_GEN_V_0.8_VacuumIdleTime", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "VacuumIdleTime", 80.0 },
                    { "TPU_58D_AS_GEN_V_0.8_VacuumPrintingTime", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "VacuumPrintingTime", 96.0 },
                    { "TPU_58D_AS_GEN_V_0.8_WipeTemp", new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"), "WipeTemp", 220.0 },
                    { "TPU_95A_GEN_V_0.4_BrushTemp", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "BrushTemp", 210.0 },
                    { "TPU_95A_GEN_V_0.4_CalibrationTemp", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "CalibrationTemp", 120.0 },
                    { "TPU_95A_GEN_V_0.4_ExtruderContinousCurrent", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "ExtruderContinousCurrent", 1.5 },
                    { "TPU_95A_GEN_V_0.4_ExtruderPeakCurrent", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "ExtruderPeakCurrent", 2.0 },
                    { "TPU_95A_GEN_V_0.4_LoadLength", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "LoadLength", 150.0 },
                    { "TPU_95A_GEN_V_0.4_MaxExtruderCurrent", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "MaxExtruderCurrent", 1.5 },
                    { "TPU_95A_GEN_V_0.4_PurgeLength", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "PurgeLength", 50.0 },
                    { "TPU_95A_GEN_V_0.4_PurgeTemp", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "PurgeTemp", 300.0 },
                    { "TPU_95A_GEN_V_0.4_PurgeVelocity", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "PurgeVelocity", 3.0 },
                    { "TPU_95A_GEN_V_0.4_StandbyTemp", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "StandbyTemp", 130.0 },
                    { "TPU_95A_GEN_V_0.4_UnloadCurrent", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "UnloadCurrent", 1.5 },
                    { "TPU_95A_GEN_V_0.4_UnloadLength", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "UnloadLength", 100.0 },
                    { "TPU_95A_GEN_V_0.4_UnloadTemp", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "UnloadTemp", 200.0 },
                    { "TPU_95A_GEN_V_0.4_UnloadVelocity", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "UnloadVelocity", 5.0 },
                    { "TPU_95A_GEN_V_0.4_VacuumIdleTime", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "VacuumIdleTime", 80.0 },
                    { "TPU_95A_GEN_V_0.4_VacuumPrintingTime", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "VacuumPrintingTime", 96.0 },
                    { "TPU_95A_GEN_V_0.4_WipeTemp", new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"), "WipeTemp", 220.0 },
                    { "TPU_95A_GEN_V_0.8_BrushTemp", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "BrushTemp", 210.0 },
                    { "TPU_95A_GEN_V_0.8_CalibrationTemp", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "CalibrationTemp", 120.0 },
                    { "TPU_95A_GEN_V_0.8_ExtruderContinousCurrent", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "ExtruderContinousCurrent", 1.5 },
                    { "TPU_95A_GEN_V_0.8_ExtruderPeakCurrent", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "ExtruderPeakCurrent", 2.0 },
                    { "TPU_95A_GEN_V_0.8_LoadLength", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "LoadLength", 150.0 },
                    { "TPU_95A_GEN_V_0.8_MaxExtruderCurrent", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "MaxExtruderCurrent", 1.5 },
                    { "TPU_95A_GEN_V_0.8_PurgeLength", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "PurgeLength", 50.0 },
                    { "TPU_95A_GEN_V_0.8_PurgeTemp", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "PurgeTemp", 280.0 },
                    { "TPU_95A_GEN_V_0.8_PurgeVelocity", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "PurgeVelocity", 5.0 },
                    { "TPU_95A_GEN_V_0.8_StandbyTemp", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "StandbyTemp", 130.0 },
                    { "TPU_95A_GEN_V_0.8_UnloadCurrent", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "UnloadCurrent", 1.5 },
                    { "TPU_95A_GEN_V_0.8_UnloadLength", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "UnloadLength", 100.0 },
                    { "TPU_95A_GEN_V_0.8_UnloadTemp", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "UnloadTemp", 200.0 },
                    { "TPU_95A_GEN_V_0.8_UnloadVelocity", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "UnloadVelocity", 5.0 },
                    { "TPU_95A_GEN_V_0.8_VacuumIdleTime", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "VacuumIdleTime", 80.0 },
                    { "TPU_95A_GEN_V_0.8_VacuumPrintingTime", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "VacuumPrintingTime", 96.0 },
                    { "TPU_95A_GEN_V_0.8_WipeTemp", new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"), "WipeTemp", 220.0 },
                    { "VXL 90_GEN_V_0.4_BrushTemp", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "BrushTemp", 250.0 },
                    { "VXL 90_GEN_V_0.4_CalibrationTemp", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "CalibrationTemp", 150.0 },
                    { "VXL 90_GEN_V_0.4_ExtruderContinousCurrent", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "ExtruderContinousCurrent", 1.5 },
                    { "VXL 90_GEN_V_0.4_ExtruderPeakCurrent", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "ExtruderPeakCurrent", 2.0 },
                    { "VXL 90_GEN_V_0.4_LoadLength", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "LoadLength", 150.0 },
                    { "VXL 90_GEN_V_0.4_MaxExtruderCurrent", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "MaxExtruderCurrent", 1.5 },
                    { "VXL 90_GEN_V_0.4_PurgeLength", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "PurgeLength", 50.0 },
                    { "VXL 90_GEN_V_0.4_PurgeTemp", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "PurgeTemp", 260.0 },
                    { "VXL 90_GEN_V_0.4_PurgeVelocity", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "PurgeVelocity", 3.0 },
                    { "VXL 90_GEN_V_0.4_StandbyTemp", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "StandbyTemp", 160.0 },
                    { "VXL 90_GEN_V_0.4_UnloadCurrent", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "UnloadCurrent", 1.5 },
                    { "VXL 90_GEN_V_0.4_UnloadLength", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "UnloadLength", 100.0 },
                    { "VXL 90_GEN_V_0.4_UnloadTemp", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "UnloadTemp", 200.0 },
                    { "VXL 90_GEN_V_0.4_UnloadVelocity", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "UnloadVelocity", 10.0 },
                    { "VXL 90_GEN_V_0.4_VacuumIdleTime", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "VacuumIdleTime", 80.0 },
                    { "VXL 90_GEN_V_0.4_VacuumPrintingTime", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "VacuumPrintingTime", 96.0 },
                    { "VXL 90_GEN_V_0.4_WipeTemp", new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"), "WipeTemp", 260.0 },
                    { "VXL 90_GEN_V_0.8_BrushTemp", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "BrushTemp", 250.0 },
                    { "VXL 90_GEN_V_0.8_CalibrationTemp", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "CalibrationTemp", 150.0 },
                    { "VXL 90_GEN_V_0.8_ExtruderContinousCurrent", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "ExtruderContinousCurrent", 1.5 },
                    { "VXL 90_GEN_V_0.8_ExtruderPeakCurrent", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "ExtruderPeakCurrent", 2.0 },
                    { "VXL 90_GEN_V_0.8_LoadLength", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "LoadLength", 150.0 },
                    { "VXL 90_GEN_V_0.8_MaxExtruderCurrent", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "MaxExtruderCurrent", 1.5 },
                    { "VXL 90_GEN_V_0.8_PurgeLength", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "PurgeLength", 50.0 },
                    { "VXL 90_GEN_V_0.8_PurgeTemp", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "PurgeTemp", 270.0 },
                    { "VXL 90_GEN_V_0.8_PurgeVelocity", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "PurgeVelocity", 5.0 },
                    { "VXL 90_GEN_V_0.8_StandbyTemp", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "StandbyTemp", 160.0 },
                    { "VXL 90_GEN_V_0.8_UnloadCurrent", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "UnloadCurrent", 1.5 },
                    { "VXL 90_GEN_V_0.8_UnloadLength", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "UnloadLength", 100.0 },
                    { "VXL 90_GEN_V_0.8_UnloadTemp", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "UnloadTemp", 200.0 },
                    { "VXL 90_GEN_V_0.8_UnloadVelocity", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "UnloadVelocity", 10.0 },
                    { "VXL 90_GEN_V_0.8_VacuumIdleTime", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "VacuumIdleTime", 80.0 },
                    { "VXL 90_GEN_V_0.8_VacuumPrintingTime", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "VacuumPrintingTime", 96.0 },
                    { "VXL 90_GEN_V_0.8_WipeTemp", new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"), "WipeTemp", 260.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS-PreHeatTemp");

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
                keyValue: "PEEK-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "BedSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90-AnnealingTemp");

            migrationBuilder.DeleteData(
                table: "ChamberSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90-PreHeatTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085 Support_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "ABS_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "Altitude_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HIPS_GEN_V_0.8_WipeTemp");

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
                keyValue: "PEEK_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEEK_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PEKK_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PPSCF_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "S10_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_58D_AS_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_95A_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.4_WipeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_BrushTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_CalibrationTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_LoadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_MaxExtruderCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_PurgeLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_PurgeTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_PurgeVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_StandbyTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_UnloadCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_UnloadLength");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_UnloadTemp");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_UnloadVelocity");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "VXL 90_GEN_V_0.8_WipeTemp");

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("04697725-c477-4cc9-a476-1d5e6e1dec9e"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("3000c8df-fd8d-4000-b24d-bad5e07fea8a"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("34a09868-8323-4b6e-8817-6e9b12c9eb7f"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("6264c47e-5ecb-4727-bf8e-73ea6f180775"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("71e917e9-60ba-413e-ad06-780b8befe66a"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("79744c42-f545-4abe-9923-af99d6c6d0d0"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("8805ff5f-53ba-443d-9694-31a236337aa1"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("890d420a-53e6-42af-8855-e1de4afc3f30"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("8c3f001a-a051-4468-8663-fc381fe7c417"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("a8de505c-9ae6-4656-828b-bdcf9034d195"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("cb634572-f3fa-47cc-9c7b-e53f59791cab"));

            migrationBuilder.DeleteData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("d70f828b-e8f6-4dff-bce6-3e119d17fa46"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("39f0f288-7c88-474c-8cbb-5bc84f62bb06"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("3d76ea8f-b1af-4982-abd6-d97be6151c6a"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("3f766b26-7059-4f4c-8c41-3d96c518fefd"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("596596f7-82ab-49d2-854a-fa89f51274b9"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("5ab274e9-c295-4772-9d52-b80b186ed137"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("7268b146-59c3-494d-82c1-9de90e4ab8d0"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("7919c150-9665-4cb2-8875-3a7cf2b6d57b"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("80747805-d578-4c60-92eb-923e705f9a8e"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("8143a7c7-288b-42e7-9fa9-dccc191a0131"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("a14a8fbc-5d3e-4706-88c9-326e00730df2"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("b1e43779-884c-4001-b42b-391338e91aff"));

            migrationBuilder.DeleteData(
                table: "ChamberSetups",
                keyColumn: "Id",
                keyValue: new Guid("c333b730-76f4-4f03-9347-f303cce359a6"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("0229e195-370a-41c9-9e47-462c17587bf8"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("0ab8efaa-fcf2-4f76-b0aa-609d9c40c35b"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("16fef5d7-d729-4cd9-bdff-d790188cb4ba"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("27157670-f54a-4342-a2eb-21dd4e1ca2fa"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("30db595e-cc4c-4ee3-bb3b-01f6a332a663"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("34d9da60-7ae6-4771-82bd-273afeda9a57"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("3dbc4e64-8d6c-434e-88e9-b49bc00aa373"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("4b2985e6-00d8-4aba-b9ef-f99a030217e3"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("4fb4a112-7e7e-4dce-8092-d5732885210c"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("58bda0c8-275a-4a32-8dad-236c45cbbbc7"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("6d4cbe57-af4f-445f-ad94-5bbdac621b75"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("8ded791a-9e3b-4234-b7ad-237274edd4a8"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("91fa6349-2bcd-4801-8144-02a0519337eb"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("961c4f47-25cf-4be6-9c4a-a8b466f9c6bc"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("9db48acf-be2e-4a31-ae82-ddc82d9374e8"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("9e34dd56-78a8-4252-aa71-f2550d085ac6"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("ad4c96fc-df3e-4af6-8588-7c3b443e65b4"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("b1713b35-eaa6-47f3-839f-c22933b8093d"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("b460748c-a7c0-42c5-9ba6-a790cfa4436f"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("bc296a1b-a944-4e47-824d-71cba37e3e42"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("d7ef3d53-37cd-483a-a182-178cbec5e1be"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("e729f6a2-9dc2-450b-a609-caaee2754a1b"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("ea78bc61-23a0-4a30-a063-f85ee1100e12"));

            migrationBuilder.DeleteData(
                table: "HeadSetups",
                keyColumn: "Id",
                keyValue: new Guid("f1da32ab-1f6b-49d4-9608-e3ef44469335"));

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "9085 Support");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "ABS");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "Altitude");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "HIPS");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "HTN_CF");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PEEK");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PEKK");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "PPSCF");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "S10");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "TPU_58D_AS");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "TPU_95A");

            migrationBuilder.DeleteData(
                table: "Materials",
                keyColumn: "Name",
                keyValue: "VXL 90");

            migrationBuilder.InsertData(
                table: "BedSetupParameters",
                columns: new[] { "Id_Combination", "BedSetupId", "Parameter", "Value" },
                values: new object[] { "PET_CFF-AnnealingTemp", new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"), "AnnealingTemp", 20.0 });

            migrationBuilder.UpdateData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("80a4060a-7cde-4a6f-ada7-d47492f2db51"),
                column: "BedTypeId",
                value: "PEI_P");

            migrationBuilder.UpdateData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("863e7d9e-f156-41b5-a79c-04b7b97b4aed"),
                column: "BedTypeId",
                value: "PEI_F");

            migrationBuilder.UpdateData(
                table: "BedSetups",
                keyColumn: "Id",
                keyValue: new Guid("9fa0d7df-9554-483f-bb8c-55ef80fafa11"),
                column: "BedTypeId",
                value: "PEI_P");

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_PurgeTemp",
                column: "Value",
                value: 425.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_PurgeVelocity",
                column: "Value",
                value: 3.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 360.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_UnloadVelocity",
                column: "Value",
                value: 5.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 70.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 95.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 425.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 360.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_UnloadVelocity",
                column: "Value",
                value: 5.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 70.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "9085_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 95.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_UnloadTemp",
                column: "Value",
                value: 255.0);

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
                keyValue: "HTN_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 255.0);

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
                keyValue: "PA_CF_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PA_CF_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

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
                value: 70.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_PurgeTemp",
                column: "Value",
                value: 280.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_UnloadTemp",
                column: "Value",
                value: 250.0);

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
                value: 70.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PET_CF_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 80.0);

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
                keyValue: "TPU_74D_GEN_V_0.4_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.4_VacuumPrintingTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_VacuumIdleTime",
                column: "Value",
                value: 50.0);

            migrationBuilder.UpdateData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "TPU_74D_GEN_V_0.8_VacuumPrintingTime",
                column: "Value",
                value: 50.0);
        }
    }
}
