using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PlanillaSemanal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlanillaConceptosFormulas",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoTrabajadorCode = table.Column<string>(type: "char(3)", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: true),
                    ConceptoCode = table.Column<string>(type: "char(5)", nullable: false),
                    FormulaCode = table.Column<string>(type: "char(3)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanillaConceptosFormulas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlanillaNovedades",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    WeekCode = table.Column<string>(type: "char(2)", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    Code = table.Column<string>(type: "varchar(5)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanillaNovedades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlanillasTrabajador",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    WeekCode = table.Column<string>(type: "char(2)", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    TipoTrabajadorCode = table.Column<string>(type: "char(3)", nullable: false),
                    SueldoBasico = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AfpCode = table.Column<string>(type: "char(3)", nullable: true),
                    TotalIngresos = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDescuentos = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAportes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Neto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanillasTrabajador", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanillasTrabajador_Trabajadores_TrabajadorCode",
                        column: x => x.TrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlanillasTrabajadorLineas",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanillaTrabajadorId = table.Column<int>(type: "int", nullable: false),
                    ConceptoCode = table.Column<string>(type: "char(5)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanillasTrabajadorLineas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanillasTrabajadorLineas_PlanillasTrabajador_PlanillaTrabajadorId",
                        column: x => x.PlanillaTrabajadorId,
                        principalSchema: "rrhh",
                        principalTable: "PlanillasTrabajador",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UX_PlanillaConceptosFormulas_Tipo_Trabajador_Concepto",
                schema: "rrhh",
                table: "PlanillaConceptosFormulas",
                columns: new[] { "TipoTrabajadorCode", "TrabajadorCode", "ConceptoCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_PlanillaNovedades_Semana_Trabajador_Codigo",
                schema: "rrhh",
                table: "PlanillaNovedades",
                columns: new[] { "Year", "WeekCode", "TrabajadorCode", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlanillasTrabajador_TrabajadorCode",
                schema: "rrhh",
                table: "PlanillasTrabajador",
                column: "TrabajadorCode");

            migrationBuilder.CreateIndex(
                name: "UX_PlanillasTrabajador_Semana_Trabajador",
                schema: "rrhh",
                table: "PlanillasTrabajador",
                columns: new[] { "Year", "WeekCode", "TrabajadorCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_PlanillasTrabajadorLineas_Planilla_Concepto",
                schema: "rrhh",
                table: "PlanillasTrabajadorLineas",
                columns: new[] { "PlanillaTrabajadorId", "ConceptoCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlanillaConceptosFormulas",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "PlanillaNovedades",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "PlanillasTrabajadorLineas",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "PlanillasTrabajador",
                schema: "rrhh");
        }
    }
}
