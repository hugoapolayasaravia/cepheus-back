using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MaquinasVales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaquinasPlanta",
                schema: "mantenimiento",
                columns: table => new
                {
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    MaquinaCode = table.Column<string>(type: "char(4)", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaquinasPlanta", x => new { x.PlantaCode, x.MaquinaCode });
                    table.ForeignKey(
                        name: "FK_MaquinasPlanta_Maquinas_MaquinaCode",
                        column: x => x.MaquinaCode,
                        principalSchema: "mantenimiento",
                        principalTable: "Maquinas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ValeMaquinas",
                schema: "logistica",
                columns: table => new
                {
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    ValeCode = table.Column<string>(type: "char(7)", nullable: false),
                    MaquinaCode = table.Column<string>(type: "char(4)", nullable: false),
                    FechaProceso = table.Column<DateTime>(type: "date", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Hora = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValeMaquinas", x => new { x.PlantaCode, x.ValeCode, x.MaquinaCode });
                    table.ForeignKey(
                        name: "FK_ValeMaquinas_Maquinas_MaquinaCode",
                        column: x => x.MaquinaCode,
                        principalSchema: "mantenimiento",
                        principalTable: "Maquinas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValeMaquinas_Vales_PlantaCode_ValeCode",
                        columns: x => new { x.PlantaCode, x.ValeCode },
                        principalSchema: "logistica",
                        principalTable: "Vales",
                        principalColumns: new[] { "PlantaCode", "Code" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaquinasPlanta_MaquinaCode",
                schema: "mantenimiento",
                table: "MaquinasPlanta",
                column: "MaquinaCode");

            migrationBuilder.CreateIndex(
                name: "IX_ValeMaquinas_MaquinaCode",
                schema: "logistica",
                table: "ValeMaquinas",
                column: "MaquinaCode");

            migrationBuilder.CreateIndex(
                name: "IX_ValeMaquinas_PlantaCode_MaquinaCode_Estado",
                schema: "logistica",
                table: "ValeMaquinas",
                columns: new[] { "PlantaCode", "MaquinaCode", "Estado" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaquinasPlanta",
                schema: "mantenimiento");

            migrationBuilder.DropTable(
                name: "ValeMaquinas",
                schema: "logistica");
        }
    }
}
