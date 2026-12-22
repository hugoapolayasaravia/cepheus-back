using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DocumentosCompraAuditoria2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DetractionAccount",
                schema: "logistica",
                table: "Proveedores",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CantidadEntregada",
                schema: "logistica",
                table: "OrdenServicioDetalles",
                type: "decimal(12,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "OrdenCode",
                schema: "contabilidad",
                table: "DocumentosCompra",
                type: "char(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlantaCode",
                schema: "contabilidad",
                table: "DocumentosCompra",
                type: "char(2)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Detalle",
                schema: "contabilidad",
                table: "DocumentoCompraDetalles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "OrdenItemCode",
                schema: "contabilidad",
                table: "DocumentoCompraDetalles",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosCompra_PlantaCode_OrdenCode",
                schema: "contabilidad",
                table: "DocumentosCompra",
                columns: new[] { "PlantaCode", "OrdenCode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DocumentosCompra_PlantaCode_OrdenCode",
                schema: "contabilidad",
                table: "DocumentosCompra");

            migrationBuilder.DropColumn(
                name: "DetractionAccount",
                schema: "logistica",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "CantidadEntregada",
                schema: "logistica",
                table: "OrdenServicioDetalles");

            migrationBuilder.DropColumn(
                name: "OrdenCode",
                schema: "contabilidad",
                table: "DocumentosCompra");

            migrationBuilder.DropColumn(
                name: "PlantaCode",
                schema: "contabilidad",
                table: "DocumentosCompra");

            migrationBuilder.DropColumn(
                name: "OrdenItemCode",
                schema: "contabilidad",
                table: "DocumentoCompraDetalles");

            migrationBuilder.AlterColumn<string>(
                name: "Detalle",
                schema: "contabilidad",
                table: "DocumentoCompraDetalles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
