using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HeadSetupParameters",
                columns: new[] { "Id_Combination", "HeadSetupId", "Parameter", "Value" },
                values: new object[,]
                {
                    { "HTN_CF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_CF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("fd416333-d8b9-427c-9205-2eaaf0c84260"), "ExtruderPeakCurrent", 4500.0 },
                    { "HTN_CF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_CF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("9e205c22-117a-44e3-89b1-e4fdccfe7d7b"), "ExtruderPeakCurrent", 4500.0 },
                    { "HTN_CF_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_CF_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("2c347bfc-e419-4bf5-ad86-b257109d65bc"), "ExtruderPeakCurrent", 4500.0 },
                    { "HTN_CF_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_CF_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("cfd0afed-9229-4ca9-9d84-94204559367c"), "ExtruderPeakCurrent", 4500.0 },
                    { "HTN_GEN_V_0.4_ExtruderContinousCurrent", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_GEN_V_0.4_ExtruderPeakCurrent", new Guid("a97a5bb0-ece3-4ad3-9533-7b46c665c8af"), "ExtruderPeakCurrent", 4500.0 },
                    { "HTN_GEN_V_0.8_ExtruderContinousCurrent", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_GEN_V_0.8_ExtruderPeakCurrent", new Guid("289ba967-79a7-446b-b984-d4d93fe096b7"), "ExtruderPeakCurrent", 4500.0 },
                    { "HTN_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("cd97d66f-cd60-474d-9f0b-f69c10910932"), "ExtruderPeakCurrent", 4500.0 },
                    { "HTN_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "ExtruderContinousCurrent", 2500.0 },
                    { "HTN_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("a71d4879-2aea-4244-9c72-5a35a8250620"), "ExtruderPeakCurrent", 4500.0 },
                    { "PACF_GEN_V_0.4_ExtruderContinousCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "ExtruderContinousCurrent", 2500.0 },
                    { "PACF_GEN_V_0.4_ExtruderPeakCurrent", new Guid("3ad51608-fd73-4a5d-ad96-c4a621da239e"), "ExtruderPeakCurrent", 4500.0 },
                    { "PACF_GEN_V_0.8_ExtruderContinousCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "ExtruderContinousCurrent", 2500.0 },
                    { "PACF_GEN_V_0.8_ExtruderPeakCurrent", new Guid("9a51db98-f2ce-4a83-805c-837fc57d90b5"), "ExtruderPeakCurrent", 4500.0 },
                    { "PACF_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "ExtruderContinousCurrent", 2500.0 },
                    { "PACF_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("5f57c061-37ec-4415-b98f-269b568e024e"), "ExtruderPeakCurrent", 4500.0 },
                    { "PACF_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "ExtruderContinousCurrent", 2500.0 },
                    { "PACF_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("7983e86b-202a-4673-8dbe-287185544e0f"), "ExtruderPeakCurrent", 4500.0 },
                    { "PCTG_GEN_V_0.4_ExtruderContinousCurrent", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "ExtruderContinousCurrent", 2500.0 },
                    { "PCTG_GEN_V_0.4_ExtruderPeakCurrent", new Guid("238656de-adb1-4478-81a6-8e215cdfcd96"), "ExtruderPeakCurrent", 4500.0 },
                    { "PCTG_GEN_V_0.8_ExtruderContinousCurrent", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "ExtruderContinousCurrent", 2500.0 },
                    { "PCTG_GEN_V_0.8_ExtruderPeakCurrent", new Guid("dd69c8a2-f00d-4f96-b3c2-00f7c4e47a50"), "ExtruderPeakCurrent", 4500.0 },
                    { "PCTG_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "ExtruderContinousCurrent", 2500.0 },
                    { "PCTG_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("5799044f-412f-4e3e-bb70-00b8ffa67738"), "ExtruderPeakCurrent", 4500.0 },
                    { "PCTG_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "ExtruderContinousCurrent", 2500.0 },
                    { "PCTG_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("b857cdb0-9fd5-405b-bc5d-4d87592a5146"), "ExtruderPeakCurrent", 4500.0 },
                    { "PLA_GEN_V_0.4_ExtruderContinousCurrent", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "ExtruderContinousCurrent", 2500.0 },
                    { "PLA_GEN_V_0.4_ExtruderPeakCurrent", new Guid("4bed98a4-fd9f-4866-a0b3-46cc6fbbcadb"), "ExtruderPeakCurrent", 4500.0 },
                    { "PLA_GEN_V_0.8_ExtruderContinousCurrent", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "ExtruderContinousCurrent", 2500.0 },
                    { "PLA_GEN_V_0.8_ExtruderPeakCurrent", new Guid("77f0015f-fce3-4ca0-9ffe-cc0c018450d6"), "ExtruderPeakCurrent", 4500.0 },
                    { "PLA_GEN_VI_0.4_ExtruderContinousCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "ExtruderContinousCurrent", 2500.0 },
                    { "PLA_GEN_VI_0.4_ExtruderPeakCurrent", new Guid("193aa896-6b3a-42d6-8b36-c5ab49626b3e"), "ExtruderPeakCurrent", 4500.0 },
                    { "PLA_GEN_VI_0.8_ExtruderContinousCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "ExtruderContinousCurrent", 2500.0 },
                    { "PLA_GEN_VI_0.8_ExtruderPeakCurrent", new Guid("04d173fc-2286-40a9-b97b-142ed5ce8e23"), "ExtruderPeakCurrent", 4500.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                keyValue: "HTN_CF_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_V_0.8_ExtruderPeakCurrent");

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
                keyValue: "HTN_CF_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_CF_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_V_0.8_ExtruderPeakCurrent");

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
                keyValue: "HTN_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "HTN_GEN_VI_0.8_ExtruderPeakCurrent");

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
                keyValue: "PACF_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_V_0.8_ExtruderPeakCurrent");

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
                keyValue: "PACF_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PACF_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_V_0.8_ExtruderPeakCurrent");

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
                keyValue: "PCTG_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PCTG_GEN_VI_0.8_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.4_ExtruderPeakCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_V_0.8_ExtruderPeakCurrent");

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
                keyValue: "PLA_GEN_VI_0.8_ExtruderContinousCurrent");

            migrationBuilder.DeleteData(
                table: "HeadSetupParameters",
                keyColumn: "Id_Combination",
                keyValue: "PLA_GEN_VI_0.8_ExtruderPeakCurrent");
        }
    }
}
