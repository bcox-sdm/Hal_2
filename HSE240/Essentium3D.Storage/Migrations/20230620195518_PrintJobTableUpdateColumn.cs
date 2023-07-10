using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class PrintJobTableUpdateColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TONozzle",
                table: "PrintJobs",
                newName: "T0Nozzle");

            migrationBuilder.RenameColumn(
                name: "TOMaterial",
                table: "PrintJobs",
                newName: "T0Material");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "T0Nozzle",
                table: "PrintJobs",
                newName: "TONozzle");

            migrationBuilder.RenameColumn(
                name: "T0Material",
                table: "PrintJobs",
                newName: "TOMaterial");
        }
    }
}
