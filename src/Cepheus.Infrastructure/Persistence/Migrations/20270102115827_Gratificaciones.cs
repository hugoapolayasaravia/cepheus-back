using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Gratificaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gratificaciones",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<string>(type: "char(2)", nullable: false),
                    TipoTrabajadorCode = table.Column<string>(type: "char(3)", nullable: false),
                    LaborDesde = table.Column<DateTime>(type: "date", nullable: false),
                    LaborHasta = table.Column<DateTime>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gratificaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GratificacionesDetalle",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GratificacionId = table.Column<int>(type: "int", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    SueldoBasico = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AsignacionFamiliar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Promedios = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Base = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Meses = table.Column<int>(type: "int", nullable: false),
                    Dias = table.Column<int>(type: "int", nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GratificacionesDetalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GratificacionesDetalle_Gratificaciones_GratificacionId",
                        column: x => x.GratificacionId,
                        principalSchema: "rrhh",
                        principalTable: "Gratificaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GratificacionesDetalle_Trabajadores_TrabajadorCode",
                        column: x => x.TrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_Gratificaciones_Mes_Tipo",
                schema: "rrhh",
                table: "Gratificaciones",
                columns: new[] { "Year", "Month", "TipoTrabajadorCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GratificacionesDetalle_TrabajadorCode",
                schema: "rrhh",
                table: "GratificacionesDetalle",
                column: "TrabajadorCode");

            migrationBuilder.CreateIndex(
                name: "UX_GratificacionesDetalle_Trabajador",
                schema: "rrhh",
                table: "GratificacionesDetalle",
                columns: new[] { "GratificacionId", "TrabajadorCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GratificacionesDetalle",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "Gratificaciones",
                schema: "rrhh");
        }
    }
}
