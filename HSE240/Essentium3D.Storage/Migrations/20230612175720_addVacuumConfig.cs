using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class addVacuumConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "HTN_CF_GEN_V_0.4_VacuumIdleTime", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_V_0.4_VacuumPrintingTime", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_V_0.8_VacuumIdleTime", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_V_0.8_VacuumPrintingTime", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_VI_0.4_VacuumIdleTime", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_VI_0.4_VacuumPrintingTime", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "VacuumPrintingTime", 96.0 },
                    { "HTN_CF_GEN_VI_0.8_VacuumIdleTime", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "VacuumIdleTime", 80.0 },
                    { "HTN_CF_GEN_VI_0.8_VacuumPrintingTime", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "VacuumPrintingTime", 96.0 },
                    { "HTN_GEN_V_0.4_VacuumIdleTime", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "VacuumIdleTime", 80.0 },
                    { "HTN_GEN_V_0.4_VacuumPrintingTime", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "VacuumPrintingTime", 96.0 },
                    { "HTN_GEN_V_0.8_VacuumIdleTime", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "VacuumIdleTime", 80.0 },
                    { "HTN_GEN_V_0.8_VacuumPrintingTime", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "VacuumPrintingTime", 96.0 },
                    { "HTN_GEN_VI_0.4_VacuumIdleTime", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "VacuumIdleTime", 80.0 },
                    { "HTN_GEN_VI_0.4_VacuumPrintingTime", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "VacuumPrintingTime", 96.0 },
                    { "HTN_GEN_VI_0.8_VacuumIdleTime", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "VacuumIdleTime", 80.0 },
                    { "HTN_GEN_VI_0.8_VacuumPrintingTime", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_V_0.4_VacuumIdleTime", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_V_0.4_VacuumPrintingTime", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_V_0.8_VacuumIdleTime", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_V_0.8_VacuumPrintingTime", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_VI_0.4_VacuumIdleTime", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_VI_0.4_VacuumPrintingTime", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "VacuumPrintingTime", 96.0 },
                    { "PACF_GEN_VI_0.8_VacuumIdleTime", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "VacuumIdleTime", 80.0 },
                    { "PACF_GEN_VI_0.8_VacuumPrintingTime", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "VacuumPrintingTime", 96.0 },
                    { "PCTG_GEN_V_0.4_VacuumIdleTime", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "VacuumIdleTime", 80.0 },
                    { "PCTG_GEN_V_0.4_VacuumPrintingTime", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "VacuumPrintingTime", 96.0 },
                    { "PCTG_GEN_V_0.8_VacuumIdleTime", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "VacuumIdleTime", 80.0 },
                    { "PCTG_GEN_V_0.8_VacuumPrintingTime", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "VacuumPrintingTime", 96.0 },
                    { "PCTG_GEN_VI_0.4_VacuumIdleTime", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "VacuumIdleTime", 80.0 },
                    { "PCTG_GEN_VI_0.4_VacuumPrintingTime", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "VacuumPrintingTime", 96.0 },
                    { "PCTG_GEN_VI_0.8_VacuumIdleTime", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "VacuumIdleTime", 80.0 },
                    { "PCTG_GEN_VI_0.8_VacuumPrintingTime", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "VacuumPrintingTime", 96.0 },
                    { "PLA_GEN_V_0.4_VacuumIdleTime", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "VacuumIdleTime", 80.0 },
                    { "PLA_GEN_V_0.4_VacuumPrintingTime", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "VacuumPrintingTime", 96.0 },
                    { "PLA_GEN_V_0.8_VacuumIdleTime", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "VacuumIdleTime", 80.0 },
                    { "PLA_GEN_V_0.8_VacuumPrintingTime", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "VacuumPrintingTime", 96.0 },
                    { "PLA_GEN_VI_0.4_VacuumIdleTime", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "VacuumIdleTime", 80.0 },
                    { "PLA_GEN_VI_0.4_VacuumPrintingTime", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "VacuumPrintingTime", 96.0 },
                    { "PLA_GEN_VI_0.8_VacuumIdleTime", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "VacuumIdleTime", 80.0 },
                    { "PLA_GEN_VI_0.8_VacuumPrintingTime", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "VacuumPrintingTime", 96.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                keyValue: "HTN_CF_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_VacuumPrintingTime");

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
                keyValue: "HTN_CF_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_VacuumPrintingTime");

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
                keyValue: "HTN_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_VacuumPrintingTime");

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
                keyValue: "PACF_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_VacuumPrintingTime");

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
                keyValue: "PACF_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_VacuumPrintingTime");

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
                keyValue: "PCTG_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_VacuumPrintingTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_VacuumPrintingTime");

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
                keyValue: "PLA_GEN_VI_0.8_VacuumIdleTime");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_VacuumPrintingTime");
        }
    }
}
