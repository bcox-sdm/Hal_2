using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class PrinterGeneralConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrinterGeneralConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TurnOffLightTime = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrinterGeneralConfigurations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "PrinterGeneralConfigurations",
                columns: new[] { "Id", "TurnOffLightTime" },
                values: new object[] { new Guid("20463577-6627-45f6-a742-83012ebccfb2"), 60000 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrinterGeneralConfigurations");
        }
    }
}
