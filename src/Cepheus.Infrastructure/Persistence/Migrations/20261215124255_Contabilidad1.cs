using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Contabilidad1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SupervisorId",
                schema: "admin",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChequesVarios",
                schema: "contabilidad",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(10)", nullable: false),
                    NumeroCheque = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    NumeroControl = table.Column<string>(type: "char(1)", nullable: false, defaultValue: "*"),
                    BancoCode = table.Column<string>(type: "char(3)", nullable: false),
                    CuentaBancariaNumero = table.Column<string>(type: "char(20)", nullable: false),
                    CuentaContableCode = table.Column<string>(type: "char(8)", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "date", nullable: false),
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    PagarA = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Glosa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TotalSol = table.Column<decimal>(type: "decimal(24,2)", nullable: false, defaultValue: 0m),
                    AsientoCancelacionCode = table.Column<string>(type: "char(13)", nullable: true),
                    AsientoAnulacionCode = table.Column<string>(type: "char(13)", nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    FechaAnulacion = table.Column<DateTime>(type: "date", nullable: true),
                    ComprobanteCajaBancosImpreso = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChequesVarios", x => x.Code);
                    table.ForeignKey(
                        name: "FK_ChequesVarios_Bancos_BancoCode",
                        column: x => x.BancoCode,
                        principalSchema: "comun",
                        principalTable: "Bancos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChequesVarios_CuentasBancarias_BancoCode_CuentaBancariaNumero",
                        columns: x => new { x.BancoCode, x.CuentaBancariaNumero },
                        principalSchema: "contabilidad",
                        principalTable: "CuentasBancarias",
                        principalColumns: new[] { "BankCode", "AccountNumber" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChequesVarios_CuentasContables_CuentaContableCode",
                        column: x => x.CuentaContableCode,
                        principalSchema: "contabilidad",
                        principalTable: "CuentasContables",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChequesVarios_Plantas_PlantaCode",
                        column: x => x.PlantaCode,
                        principalSchema: "comun",
                        principalTable: "Plantas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetraccionesVenta",
                schema: "facturacion",
                columns: table => new
                {
                    Year = table.Column<string>(type: "char(4)", nullable: false),
                    LotNumber = table.Column<string>(type: "char(4)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    ProcessDate = table.Column<DateTime>(type: "date", nullable: false),
                    Series1 = table.Column<string>(type: "char(3)", nullable: true),
                    Series2 = table.Column<string>(type: "char(3)", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    DocumentCount = table.Column<int>(type: "int", nullable: false),
                    TotalSol = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetraccionesVenta", x => new { x.Year, x.LotNumber });
                });

            migrationBuilder.CreateTable(
                name: "DocumentoCompraGuiasTransporte",
                schema: "contabilidad",
                columns: table => new
                {
                    ComprobantePagoCode = table.Column<string>(type: "char(2)", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "char(15)", nullable: false),
                    ProveedorCode = table.Column<string>(type: "char(5)", nullable: false),
                    GuiaNumber = table.Column<string>(type: "char(10)", nullable: false),
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    FechaEmisionGuia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEmisionDocumento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransportistaCode = table.Column<string>(type: "char(4)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentoCompraGuiasTransporte", x => new { x.ComprobantePagoCode, x.NumeroDocumento, x.ProveedorCode, x.GuiaNumber });
                    table.ForeignKey(
                        name: "FK_DocumentoCompraGuiasTransporte_DocumentosCompra_ComprobantePagoCode_NumeroDocumento_ProveedorCode",
                        columns: x => new { x.ComprobantePagoCode, x.NumeroDocumento, x.ProveedorCode },
                        principalSchema: "contabilidad",
                        principalTable: "DocumentosCompra",
                        principalColumns: new[] { "ComprobantePagoCode", "NumeroDocumento", "ProveedorCode" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentoCompraGuiasTransporte_GuiasRemisionVenta_GuiaNumber",
                        column: x => x.GuiaNumber,
                        principalSchema: "facturacion",
                        principalTable: "GuiasRemisionVenta",
                        principalColumn: "Number",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentoCompraGuiasTransporte_Plantas_PlantaCode",
                        column: x => x.PlantaCode,
                        principalSchema: "comun",
                        principalTable: "Plantas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentoCompraGuiasTransporte_TransportistasVentas_TransportistaCode",
                        column: x => x.TransportistaCode,
                        principalSchema: "facturacion",
                        principalTable: "TransportistasVentas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FletesTarifa",
                schema: "facturacion",
                columns: table => new
                {
                    FleteCode = table.Column<string>(type: "char(2)", nullable: false),
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    ProductoTipoCode = table.Column<string>(type: "char(2)", nullable: false),
                    ProductoCode = table.Column<string>(type: "char(4)", nullable: false),
                    TransportistaCode = table.Column<string>(type: "char(4)", nullable: false, defaultValue: "0000"),
                    Amount = table.Column<decimal>(type: "decimal(18,5)", nullable: false, defaultValue: 0m),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FletesTarifa", x => new { x.FleteCode, x.PlantaCode, x.ProductoTipoCode, x.ProductoCode, x.TransportistaCode });
                    table.ForeignKey(
                        name: "FK_FletesTarifa_Fletes_FleteCode",
                        column: x => x.FleteCode,
                        principalSchema: "facturacion",
                        principalTable: "Fletes",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FletesTarifa_Plantas_PlantaCode",
                        column: x => x.PlantaCode,
                        principalSchema: "comun",
                        principalTable: "Plantas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FletesTarifa_Productos_ProductoTipoCode_ProductoCode",
                        columns: x => new { x.ProductoTipoCode, x.ProductoCode },
                        principalSchema: "facturacion",
                        principalTable: "Productos",
                        principalColumns: new[] { "TipoProductoCode", "Code" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChequesVariosLineas",
                schema: "contabilidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChequeCode = table.Column<string>(type: "char(10)", nullable: false),
                    Item = table.Column<int>(type: "int", nullable: false),
                    CuentaContableCode = table.Column<string>(type: "char(8)", nullable: false),
                    AnexoTipoCode = table.Column<string>(type: "char(3)", nullable: true),
                    AnexoCode = table.Column<string>(type: "char(5)", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    MontoSol = table.Column<decimal>(type: "decimal(24,2)", nullable: false, defaultValue: 0m),
                    ComprobantePagoCode = table.Column<string>(type: "char(2)", nullable: false, defaultValue: "00"),
                    NumeroDocumento = table.Column<string>(type: "char(15)", nullable: true),
                    ProveedorCode = table.Column<string>(type: "char(5)", nullable: true),
                    CajaChicaCode = table.Column<string>(type: "char(5)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChequesVariosLineas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChequesVariosLineas_ChequesVarios_ChequeCode",
                        column: x => x.ChequeCode,
                        principalSchema: "contabilidad",
                        principalTable: "ChequesVarios",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChequesVariosLineas_CuentasContables_CuentaContableCode",
                        column: x => x.CuentaContableCode,
                        principalSchema: "contabilidad",
                        principalTable: "CuentasContables",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetraccionesVentaDocumentos",
                schema: "facturacion",
                columns: table => new
                {
                    Year = table.Column<string>(type: "char(4)", nullable: false),
                    LotNumber = table.Column<string>(type: "char(4)", nullable: false),
                    Line = table.Column<int>(type: "int", nullable: false),
                    PlantCode = table.Column<string>(type: "char(2)", nullable: false),
                    ClienteCode = table.Column<string>(type: "char(5)", nullable: false),
                    Ruc = table.Column<string>(type: "varchar(15)", nullable: false),
                    TypeCode = table.Column<string>(type: "char(2)", nullable: false),
                    DocumentNumber = table.Column<string>(type: "char(10)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetraccionesVentaDocumentos", x => new { x.Year, x.LotNumber, x.Line });
                    table.ForeignKey(
                        name: "FK_DetraccionesVentaDocumentos_Clientes_ClienteCode",
                        column: x => x.ClienteCode,
                        principalSchema: "facturacion",
                        principalTable: "Clientes",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetraccionesVentaDocumentos_ComprobantesVenta_TypeCode_DocumentNumber",
                        columns: x => new { x.TypeCode, x.DocumentNumber },
                        principalSchema: "facturacion",
                        principalTable: "ComprobantesVenta",
                        principalColumns: new[] { "TypeCode", "Number" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetraccionesVentaDocumentos_DetraccionesVenta_Year_LotNumber",
                        columns: x => new { x.Year, x.LotNumber },
                        principalSchema: "facturacion",
                        principalTable: "DetraccionesVenta",
                        principalColumns: new[] { "Year", "LotNumber" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_SupervisorId",
                schema: "admin",
                table: "Users",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVarios_BancoCode_CuentaBancariaNumero",
                schema: "contabilidad",
                table: "ChequesVarios",
                columns: new[] { "BancoCode", "CuentaBancariaNumero" });

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVarios_BancoCode_NumeroCheque",
                schema: "contabilidad",
                table: "ChequesVarios",
                columns: new[] { "BancoCode", "NumeroCheque" });

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVarios_CuentaContableCode",
                schema: "contabilidad",
                table: "ChequesVarios",
                column: "CuentaContableCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVarios_Estado",
                schema: "contabilidad",
                table: "ChequesVarios",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVarios_FechaEmision",
                schema: "contabilidad",
                table: "ChequesVarios",
                column: "FechaEmision");

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVarios_PlantaCode",
                schema: "contabilidad",
                table: "ChequesVarios",
                column: "PlantaCode");

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVariosLineas_ChequeCode_Item",
                schema: "contabilidad",
                table: "ChequesVariosLineas",
                columns: new[] { "ChequeCode", "Item" });

            migrationBuilder.CreateIndex(
                name: "IX_ChequesVariosLineas_CuentaContableCode",
                schema: "contabilidad",
                table: "ChequesVariosLineas",
                column: "CuentaContableCode");

            migrationBuilder.CreateIndex(
                name: "IX_DetraccionesVenta_ProcessDate",
                schema: "facturacion",
                table: "DetraccionesVenta",
                column: "ProcessDate");

            migrationBuilder.CreateIndex(
                name: "IX_DetraccionesVenta_Status",
                schema: "facturacion",
                table: "DetraccionesVenta",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DetraccionesVentaDocumentos_ClienteCode",
                schema: "facturacion",
                table: "DetraccionesVentaDocumentos",
                column: "ClienteCode");

            migrationBuilder.CreateIndex(
                name: "IX_DetraccionesVentaDocumentos_TypeCode_DocumentNumber",
                schema: "facturacion",
                table: "DetraccionesVentaDocumentos",
                columns: new[] { "TypeCode", "DocumentNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoCompraGuiasTransporte_GuiaNumber",
                schema: "contabilidad",
                table: "DocumentoCompraGuiasTransporte",
                column: "GuiaNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoCompraGuiasTransporte_PlantaCode",
                schema: "contabilidad",
                table: "DocumentoCompraGuiasTransporte",
                column: "PlantaCode");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoCompraGuiasTransporte_TransportistaCode",
                schema: "contabilidad",
                table: "DocumentoCompraGuiasTransporte",
                column: "TransportistaCode");

            migrationBuilder.CreateIndex(
                name: "IX_FletesTarifa_PlantaCode",
                schema: "facturacion",
                table: "FletesTarifa",
                column: "PlantaCode");

            migrationBuilder.CreateIndex(
                name: "IX_FletesTarifa_ProductoTipoCode_ProductoCode",
                schema: "facturacion",
                table: "FletesTarifa",
                columns: new[] { "ProductoTipoCode", "ProductoCode" });

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Users_SupervisorId",
                schema: "admin",
                table: "Users",
                column: "SupervisorId",
                principalSchema: "admin",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Users_SupervisorId",
                schema: "admin",
                table: "Users");

            migrationBuilder.DropTable(
                name: "ChequesVariosLineas",
                schema: "contabilidad");

            migrationBuilder.DropTable(
                name: "DetraccionesVentaDocumentos",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "DocumentoCompraGuiasTransporte",
                schema: "contabilidad");

            migrationBuilder.DropTable(
                name: "FletesTarifa",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "ChequesVarios",
                schema: "contabilidad");

            migrationBuilder.DropTable(
                name: "DetraccionesVenta",
                schema: "facturacion");

            migrationBuilder.DropIndex(
                name: "IX_Users_SupervisorId",
                schema: "admin",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SupervisorId",
                schema: "admin",
                table: "Users");
        }
    }
}
