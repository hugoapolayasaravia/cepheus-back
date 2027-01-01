using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ProvisionBeneficios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProvisionesBeneficios",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<string>(type: "char(2)", nullable: false),
                    TipoTrabajadorCode = table.Column<string>(type: "char(3)", nullable: false),
                    AsientoContable = table.Column<string>(type: "char(13)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProvisionesBeneficios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProvisionesBeneficiosDetalle",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProvisionBeneficioId = table.Column<int>(type: "int", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    SueldoBasico = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    OtrosIngresos = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Guardias = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Cts = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Vacaciones = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Gratificacion = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProvisionesBeneficiosDetalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProvisionesBeneficiosDetalle_ProvisionesBeneficios_ProvisionBeneficioId",
                        column: x => x.ProvisionBeneficioId,
                        principalSchema: "rrhh",
                        principalTable: "ProvisionesBeneficios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProvisionesBeneficiosDetalle_Trabajadores_TrabajadorCode",
                        column: x => x.TrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_ProvisionesBeneficios_Mes_Tipo",
                schema: "rrhh",
                table: "ProvisionesBeneficios",
                columns: new[] { "Year", "Month", "TipoTrabajadorCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProvisionesBeneficiosDetalle_TrabajadorCode",
                schema: "rrhh",
                table: "ProvisionesBeneficiosDetalle",
                column: "TrabajadorCode");

            migrationBuilder.CreateIndex(
                name: "UX_ProvisionesBeneficiosDetalle_Trabajador",
                schema: "rrhh",
                table: "ProvisionesBeneficiosDetalle",
                columns: new[] { "ProvisionBeneficioId", "TrabajadorCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProvisionesBeneficiosDetalle",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "ProvisionesBeneficios",
                schema: "rrhh");
        }
    }
}
