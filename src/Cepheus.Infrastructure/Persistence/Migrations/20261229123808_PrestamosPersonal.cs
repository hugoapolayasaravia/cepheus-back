using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PrestamosPersonal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prestamos",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Origen = table.Column<string>(type: "char(3)", nullable: false),
                    Tipo = table.Column<string>(type: "char(3)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestamos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prestamos_Trabajadores_TrabajadorCode",
                        column: x => x.TrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrestamosCuotas",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrestamoId = table.Column<int>(type: "int", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    WeekCode = table.Column<string>(type: "char(2)", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ACuenta = table.Column<bool>(type: "bit", nullable: false),
                    Descontada = table.Column<bool>(type: "bit", nullable: false),
                    EnPlanilla = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrestamosCuotas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrestamosCuotas_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalSchema: "rrhh",
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UX_Prestamos_Trabajador_Numero",
                schema: "rrhh",
                table: "Prestamos",
                columns: new[] { "TrabajadorCode", "Numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrestamosCuotas_PrestamoId_Numero",
                schema: "rrhh",
                table: "PrestamosCuotas",
                columns: new[] { "PrestamoId", "Numero" });

            migrationBuilder.CreateIndex(
                name: "IX_PrestamosCuotas_Year_WeekCode",
                schema: "rrhh",
                table: "PrestamosCuotas",
                columns: new[] { "Year", "WeekCode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrestamosCuotas",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "Prestamos",
                schema: "rrhh");
        }
    }
}
