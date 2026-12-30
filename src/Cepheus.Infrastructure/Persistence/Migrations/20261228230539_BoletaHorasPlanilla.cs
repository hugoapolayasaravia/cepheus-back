using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BoletaHorasPlanilla : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Horas25",
                schema: "rrhh",
                table: "PlanillasTrabajador",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Horas35",
                schema: "rrhh",
                table: "PlanillasTrabajador",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Horas40",
                schema: "rrhh",
                table: "PlanillasTrabajador",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HorasDescanso",
                schema: "rrhh",
                table: "PlanillasTrabajador",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HorasOrdinarias",
                schema: "rrhh",
                table: "PlanillasTrabajador",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Horas25",
                schema: "rrhh",
                table: "PlanillasTrabajador");

            migrationBuilder.DropColumn(
                name: "Horas35",
                schema: "rrhh",
                table: "PlanillasTrabajador");

            migrationBuilder.DropColumn(
                name: "Horas40",
                schema: "rrhh",
                table: "PlanillasTrabajador");

            migrationBuilder.DropColumn(
                name: "HorasDescanso",
                schema: "rrhh",
                table: "PlanillasTrabajador");

            migrationBuilder.DropColumn(
                name: "HorasOrdinarias",
                schema: "rrhh",
                table: "PlanillasTrabajador");
        }
    }
}
