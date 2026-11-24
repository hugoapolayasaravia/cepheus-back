using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PEDIDOLOG : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrdenServicioPedidoOrigenes",
                schema: "logistica",
                columns: table => new
                {
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    OrdenServicioCode = table.Column<string>(type: "char(6)", nullable: false),
                    OrdenServicioItemNumber = table.Column<int>(type: "int", nullable: false),
                    PedidoCode = table.Column<string>(type: "char(6)", nullable: false),
                    PedidoItemNumber = table.Column<int>(type: "int", nullable: false),
                    CantidadTomada = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenServicioPedidoOrigenes", x => new { x.PlantaCode, x.OrdenServicioCode, x.OrdenServicioItemNumber, x.PedidoCode, x.PedidoItemNumber });
                    table.ForeignKey(
                        name: "FK_OrdenServicioPedidoOrigenes_OrdenServicioDetalles_PlantaCode_OrdenServicioCode_OrdenServicioItemNumber",
                        columns: x => new { x.PlantaCode, x.OrdenServicioCode, x.OrdenServicioItemNumber },
                        principalSchema: "logistica",
                        principalTable: "OrdenServicioDetalles",
                        principalColumns: new[] { "PlantaCode", "OrdenServicioCode", "ItemNumber" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenServicioPedidoOrigenes_PedidoDetalles_PlantaCode_PedidoCode_PedidoItemNumber",
                        columns: x => new { x.PlantaCode, x.PedidoCode, x.PedidoItemNumber },
                        principalSchema: "logistica",
                        principalTable: "PedidoDetalles",
                        principalColumns: new[] { "PlantaCode", "PedidoCode", "ItemNumber" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicioPedidoOrigenes_PlantaCode_PedidoCode_PedidoItemNumber",
                schema: "logistica",
                table: "OrdenServicioPedidoOrigenes",
                columns: new[] { "PlantaCode", "PedidoCode", "PedidoItemNumber" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdenServicioPedidoOrigenes",
                schema: "logistica");
        }
    }
}
