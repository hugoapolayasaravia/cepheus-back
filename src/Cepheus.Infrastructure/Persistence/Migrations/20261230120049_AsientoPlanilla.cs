using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AsientoPlanilla : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PlantaCode",
                schema: "rrhh",
                table: "trabajador_contable",
                type: "char(2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlantaCode",
                schema: "contabilidad",
                table: "PlantillasAsiento",
                type: "char(2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkerTypeCode",
                schema: "contabilidad",
                table: "PlantillaAsientoLineas",
                type: "char(3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AsientoContable",
                schema: "rrhh",
                table: "PlanillaCierres",
                type: "char(13)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlantaCode",
                schema: "rrhh",
                table: "trabajador_contable");

            migrationBuilder.DropColumn(
                name: "PlantaCode",
                schema: "contabilidad",
                table: "PlantillasAsiento");

            migrationBuilder.DropColumn(
                name: "WorkerTypeCode",
                schema: "contabilidad",
                table: "PlantillaAsientoLineas");

            migrationBuilder.DropColumn(
                name: "AsientoContable",
                schema: "rrhh",
                table: "PlanillaCierres");
        }
    }
}
