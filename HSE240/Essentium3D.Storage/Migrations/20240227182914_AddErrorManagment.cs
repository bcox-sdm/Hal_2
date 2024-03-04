using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class AddErrorManagment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RecoveryErrors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ErrorNo = table.Column<string>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecoveryErrors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecoveryValuesToChecks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Field = table.Column<string>(type: "TEXT", nullable: true),
                    Validation = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecoveryValuesToChecks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecoveryErrorFieldRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Field = table.Column<string>(type: "TEXT", nullable: true),
                    Validation = table.Column<int>(type: "INTEGER", nullable: false),
                    Contains = table.Column<bool>(type: "INTEGER", nullable: false),
                    ErrorID = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecoveryErrorFieldRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecoveryErrorFieldRules_RecoveryErrors_ErrorID",
                        column: x => x.ErrorID,
                        principalTable: "RecoveryErrors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecoveryErrorSteps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    StepNo = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    ErrorID = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecoveryErrorSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecoveryErrorSteps_RecoveryErrors_ErrorID",
                        column: x => x.ErrorID,
                        principalTable: "RecoveryErrors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "RecoveryErrors",
                columns: new[] { "Id", "Description", "ErrorNo", "Name" },
                values: new object[] { new Guid("94fcf8e2-0ab5-4d66-985e-87d7d1b1a196"), "User has pressed abort button", "2800000100001", "User Abort" });

            migrationBuilder.InsertData(
                table: "RecoveryErrorFieldRules",
                columns: new[] { "Id", "Contains", "ErrorID", "Field", "Validation" },
                values: new object[,]
                {
                    { new Guid("37a20eaa-b5de-4dff-a258-4aebb59f480f"), false, new Guid("94fcf8e2-0ab5-4d66-985e-87d7d1b1a196"), "CriticalEventCode", 2 },
                    { new Guid("a512e679-89f3-4f33-bcca-2cde5d853709"), false, new Guid("94fcf8e2-0ab5-4d66-985e-87d7d1b1a196"), "CriticalEventModel", 15 }
                });

            migrationBuilder.InsertData(
                table: "RecoveryErrorSteps",
                columns: new[] { "Id", "Description", "ErrorID", "Order", "StepNo" },
                values: new object[,]
                {
                    { new Guid("5f21687f-3cb6-48e5-82f6-55b76a2b7733"), "Recover Machine", new Guid("94fcf8e2-0ab5-4d66-985e-87d7d1b1a196"), 0, "1" },
                    { new Guid("e454c027-11c9-4eb1-a52d-a75a6bbf6b12"), "Test Nozzle or temperature commands in case of suspecting Thermal runaway", new Guid("94fcf8e2-0ab5-4d66-985e-87d7d1b1a196"), 1, "2" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecoveryErrorFieldRules_ErrorID",
                table: "RecoveryErrorFieldRules",
                column: "ErrorID");

            migrationBuilder.CreateIndex(
                name: "IX_RecoveryErrorSteps_ErrorID",
                table: "RecoveryErrorSteps",
                column: "ErrorID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecoveryErrorFieldRules");

            migrationBuilder.DropTable(
                name: "RecoveryErrorSteps");

            migrationBuilder.DropTable(
                name: "RecoveryValuesToChecks");

            migrationBuilder.DropTable(
                name: "RecoveryErrors");
        }
    }
}
