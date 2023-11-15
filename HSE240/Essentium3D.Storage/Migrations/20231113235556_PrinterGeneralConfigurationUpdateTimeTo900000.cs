using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class PrinterGeneralConfigurationUpdateTimeTo900000 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PrinterGeneralConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("20463577-6627-45f6-a742-83012ebccfb2"),
                column: "TurnOffLightTime",
                value: 900000);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PrinterGeneralConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("20463577-6627-45f6-a742-83012ebccfb2"),
                column: "TurnOffLightTime",
                value: 600000);
        }
    }
}
