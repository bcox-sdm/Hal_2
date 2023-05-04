using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Essentium3D.Storage.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BedTypes",
                columns: table => new
                {
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BedTypes", x => x.Type);
                });

            migrationBuilder.CreateTable(
                name: "LastExecutedStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PreviousStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    LastStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    ExceutionTime = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LastExecutedStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceModeTables",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MaintenanceModeId = table.Column<int>(type: "INTEGER", nullable: false),
                    PosX = table.Column<double>(type: "REAL", nullable: false),
                    PosY = table.Column<double>(type: "REAL", nullable: false),
                    PosZ = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceModeTables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "Nozzles",
                columns: table => new
                {
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nozzles", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "PreHeatRanges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MinTemperature = table.Column<double>(type: "REAL", nullable: false),
                    MaxTemperature = table.Column<double>(type: "REAL", nullable: false),
                    PreHeatTime = table.Column<double>(type: "REAL", nullable: false),
                    OpenDoorMultiplier = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreHeatRanges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrinterModels",
                columns: table => new
                {
                    Model = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    BedTypeId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrinterModels", x => x.Model);
                    table.ForeignKey(
                        name: "FK_PrinterModels_BedTypes_BedTypeId",
                        column: x => x.BedTypeId,
                        principalTable: "BedTypes",
                        principalColumn: "Type");
                });

            migrationBuilder.CreateTable(
                name: "BedSetups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MaterialId = table.Column<string>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    BedTypeId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BedSetups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BedSetups_BedTypes_BedTypeId",
                        column: x => x.BedTypeId,
                        principalTable: "BedTypes",
                        principalColumn: "Type");
                    table.ForeignKey(
                        name: "FK_BedSetups_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Name");
                });

            migrationBuilder.CreateTable(
                name: "ChamberSetups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MaterialId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChamberSetups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChamberSetups_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Name");
                });

            migrationBuilder.CreateTable(
                name: "HeadSetups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MaterialId = table.Column<string>(type: "TEXT", nullable: true),
                    NozzleId = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeadSetups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HeadSetups_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Name");
                    table.ForeignKey(
                        name: "FK_HeadSetups_Nozzles_NozzleId",
                        column: x => x.NozzleId,
                        principalTable: "Nozzles",
                        principalColumn: "Name");
                });

            migrationBuilder.CreateTable(
                name: "ToolHeads",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Index = table.Column<int>(type: "INTEGER", nullable: false),
                    NozzleId = table.Column<string>(type: "TEXT", nullable: true),
                    PrinterModelId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolHeads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToolHeads_Nozzles_NozzleId",
                        column: x => x.NozzleId,
                        principalTable: "Nozzles",
                        principalColumn: "Name");
                    table.ForeignKey(
                        name: "FK_ToolHeads_PrinterModels_PrinterModelId",
                        column: x => x.PrinterModelId,
                        principalTable: "PrinterModels",
                        principalColumn: "Model");
                });

            migrationBuilder.CreateTable(
                name: "BedSetupParameters",
                columns: table => new
                {
                    Id_Combination = table.Column<string>(type: "TEXT", nullable: false),
                    Parameter = table.Column<string>(type: "TEXT", nullable: true),
                    Value = table.Column<double>(type: "REAL", nullable: false),
                    BedSetupId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BedSetupParameters", x => x.Id_Combination);
                    table.ForeignKey(
                        name: "FK_BedSetupParameters_BedSetups_BedSetupId",
                        column: x => x.BedSetupId,
                        principalTable: "BedSetups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChamberSetupParameters",
                columns: table => new
                {
                    Id_Combination = table.Column<string>(type: "TEXT", nullable: false),
                    Parameter = table.Column<string>(type: "TEXT", nullable: true),
                    Value = table.Column<double>(type: "REAL", nullable: false),
                    ChamberSetupId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChamberSetupParameters", x => x.Id_Combination);
                    table.ForeignKey(
                        name: "FK_ChamberSetupParameters_ChamberSetups_ChamberSetupId",
                        column: x => x.ChamberSetupId,
                        principalTable: "ChamberSetups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HeadSetupParameters",
                columns: table => new
                {
                    Id_Combination = table.Column<string>(type: "TEXT", nullable: false),
                    Parameter = table.Column<string>(type: "TEXT", nullable: true),
                    Value = table.Column<double>(type: "REAL", nullable: false),
                    HeadSetupId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeadSetupParameters", x => x.Id_Combination);
                    table.ForeignKey(
                        name: "FK_HeadSetupParameters_HeadSetups_HeadSetupId",
                        column: x => x.HeadSetupId,
                        principalTable: "HeadSetups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Canisters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    MaterialId = table.Column<string>(type: "TEXT", nullable: true),
                    Index = table.Column<long>(type: "INTEGER", nullable: false),
                    NameIdentification = table.Column<string>(type: "TEXT", nullable: true),
                    ToolHeadId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Canisters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Canisters_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Name");
                    table.ForeignKey(
                        name: "FK_Canisters_ToolHeads_ToolHeadId",
                        column: x => x.ToolHeadId,
                        principalTable: "ToolHeads",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BedSetupParameters_BedSetupId",
                table: "BedSetupParameters",
                column: "BedSetupId");

            migrationBuilder.CreateIndex(
                name: "IX_BedSetups_BedTypeId",
                table: "BedSetups",
                column: "BedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BedSetups_MaterialId",
                table: "BedSetups",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_Canisters_MaterialId",
                table: "Canisters",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_Canisters_ToolHeadId",
                table: "Canisters",
                column: "ToolHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ChamberSetupParameters_ChamberSetupId",
                table: "ChamberSetupParameters",
                column: "ChamberSetupId");

            migrationBuilder.CreateIndex(
                name: "IX_ChamberSetups_MaterialId",
                table: "ChamberSetups",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HeadSetupParameters_HeadSetupId",
                table: "HeadSetupParameters",
                column: "HeadSetupId");

            migrationBuilder.CreateIndex(
                name: "IX_HeadSetups_MaterialId",
                table: "HeadSetups",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HeadSetups_NozzleId",
                table: "HeadSetups",
                column: "NozzleId");

            migrationBuilder.CreateIndex(
                name: "IX_PrinterModels_BedTypeId",
                table: "PrinterModels",
                column: "BedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolHeads_NozzleId",
                table: "ToolHeads",
                column: "NozzleId");

            migrationBuilder.CreateIndex(
                name: "IX_ToolHeads_PrinterModelId",
                table: "ToolHeads",
                column: "PrinterModelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BedSetupParameters");

            migrationBuilder.DropTable(
                name: "Canisters");

            migrationBuilder.DropTable(
                name: "ChamberSetupParameters");

            migrationBuilder.DropTable(
                name: "HeadSetupParameters");

            migrationBuilder.DropTable(
                name: "LastExecutedStatus");

            migrationBuilder.DropTable(
                name: "MaintenanceModeTables");

            migrationBuilder.DropTable(
                name: "PreHeatRanges");

            migrationBuilder.DropTable(
                name: "BedSetups");

            migrationBuilder.DropTable(
                name: "ToolHeads");

            migrationBuilder.DropTable(
                name: "ChamberSetups");

            migrationBuilder.DropTable(
                name: "HeadSetups");

            migrationBuilder.DropTable(
                name: "PrinterModels");

            migrationBuilder.DropTable(
                name: "Materials");

            migrationBuilder.DropTable(
                name: "Nozzles");

            migrationBuilder.DropTable(
                name: "BedTypes");
        }
    }
}
