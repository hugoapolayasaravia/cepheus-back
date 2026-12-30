using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PlanillaMensual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TipoPlanillaCode",
                schema: "rrhh",
                table: "TiposTrabajador",
                type: "char(1)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AfectoQuinta",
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
                name: "TipoPlanillaCode",
                schema: "rrhh",
                table: "TiposTrabajador");

            migrationBuilder.DropColumn(
                name: "AfectoQuinta",
                schema: "rrhh",
                table: "PlanillasTrabajador");
        }
    }
}
