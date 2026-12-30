using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ProgramacionOT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BrickKilnNumber",
                schema: "facturacion",
                table: "ProgramacionesOtros",
                type: "char(5)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoordinatorCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto",
                type: "char(5)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FrequencyCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto",
                type: "char(2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CuadranteCode",
                schema: "facturacion",
                table: "Obras",
                type: "varchar(4)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CoordinadoresDespacho",
                schema: "facturacion",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(5)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoordinadoresDespacho", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "CuadrantesZona",
                schema: "facturacion",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(4)", nullable: false),
                    District = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    UbigeoCode = table.Column<string>(type: "char(6)", nullable: true),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuadrantesZona", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "FrecuenciasDespacho",
                schema: "facturacion",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(2)", nullable: false),
                    Minutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FrecuenciasDespacho", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "GuiasRemisionVentaTiempos",
                schema: "facturacion",
                columns: table => new
                {
                    GuiaNumber = table.Column<string>(type: "char(10)", nullable: false),
                    Turn = table.Column<string>(type: "char(1)", nullable: false),
                    PlantDeparture = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    WorkArrival = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    PourStart = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    PourEnd = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    WorkDeparture = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    PlantArrival = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    Observations = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferenceGuiaNumber = table.Column<string>(type: "char(10)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuiasRemisionVentaTiempos", x => x.GuiaNumber);
                    table.ForeignKey(
                        name: "FK_GuiasRemisionVentaTiempos_GuiasRemisionVenta_GuiaNumber",
                        column: x => x.GuiaNumber,
                        principalSchema: "facturacion",
                        principalTable: "GuiasRemisionVenta",
                        principalColumn: "Number",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesTrabajoVentaSaldos",
                schema: "facturacion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OriginCode = table.Column<string>(type: "char(8)", nullable: false),
                    SaldoOrdenTrabajoCode = table.Column<string>(type: "char(8)", nullable: false),
                    ProgramacionCode = table.Column<string>(type: "char(8)", nullable: true),
                    ProductoTipoCode = table.Column<string>(type: "char(2)", nullable: false),
                    ProductoCode = table.Column<string>(type: "char(4)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesTrabajoVentaSaldos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesTrabajoVentaSaldos_OrdenesTrabajoVenta_OriginCode",
                        column: x => x.OriginCode,
                        principalSchema: "facturacion",
                        principalTable: "OrdenesTrabajoVenta",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesTrabajoVentaSaldos_OrdenesTrabajoVenta_SaldoOrdenTrabajoCode",
                        column: x => x.SaldoOrdenTrabajoCode,
                        principalSchema: "facturacion",
                        principalTable: "OrdenesTrabajoVenta",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProgramacionesConcretoTiemposBomba",
                schema: "facturacion",
                columns: table => new
                {
                    ProgramacionCode = table.Column<string>(type: "char(8)", nullable: false),
                    Turn = table.Column<string>(type: "char(1)", nullable: false),
                    PlantDeparture = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    WorkArrival = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    SetupStart = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    SetupEnd = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    PumpingStart = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    PumpingEnd = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    TeardownStart = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    TeardownEnd = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    WorkDeparture = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    PlantArrival = table.Column<TimeOnly>(type: "time(0)", nullable: true),
                    Observations = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramacionesConcretoTiemposBomba", x => x.ProgramacionCode);
                    table.ForeignKey(
                        name: "FK_ProgramacionesConcretoTiemposBomba_ProgramacionesConcreto_ProgramacionCode",
                        column: x => x.ProgramacionCode,
                        principalSchema: "facturacion",
                        principalTable: "ProgramacionesConcreto",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposBomba",
                schema: "facturacion",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(2)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposBomba", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "CuadrantesZonaPlanta",
                schema: "facturacion",
                columns: table => new
                {
                    CuadranteCode = table.Column<string>(type: "varchar(4)", nullable: false),
                    PlantCode = table.Column<string>(type: "char(2)", nullable: false),
                    DistanceKm = table.Column<decimal>(type: "decimal(9,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuadrantesZonaPlanta", x => new { x.CuadranteCode, x.PlantCode });
                    table.ForeignKey(
                        name: "FK_CuadrantesZonaPlanta_CuadrantesZona_CuadranteCode",
                        column: x => x.CuadranteCode,
                        principalSchema: "facturacion",
                        principalTable: "CuadrantesZona",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CuadrantesZonaPlanta_Plantas_PlantCode",
                        column: x => x.PlantCode,
                        principalSchema: "comun",
                        principalTable: "Plantas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BombasConcreto",
                schema: "facturacion",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(6)", nullable: false),
                    TipoBombaCode = table.Column<string>(type: "char(2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BombasConcreto", x => x.Code);
                    table.ForeignKey(
                        name: "FK_BombasConcreto_TiposBomba_TipoBombaCode",
                        column: x => x.TipoBombaCode,
                        principalSchema: "facturacion",
                        principalTable: "TiposBomba",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProgramacionesBomba",
                schema: "facturacion",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(8)", nullable: false),
                    ProgramDate = table.Column<DateTime>(type: "date", nullable: false),
                    ProgramTime = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    Turn = table.Column<string>(type: "char(1)", nullable: false),
                    PumpCode = table.Column<string>(type: "varchar(6)", nullable: false),
                    ClienteCode = table.Column<string>(type: "char(5)", nullable: false),
                    ObraCode = table.Column<string>(type: "char(3)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UbigeoCode = table.Column<string>(type: "char(6)", nullable: true),
                    Volume = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ElementoCode = table.Column<string>(type: "char(2)", nullable: false),
                    FrequencyCode = table.Column<string>(type: "char(2)", nullable: false),
                    Tubes = table.Column<int>(type: "int", nullable: false),
                    Supports = table.Column<int>(type: "int", nullable: false),
                    CoordinatorCode = table.Column<string>(type: "char(5)", nullable: false),
                    Observations = table.Column<string>(type: "nvarchar(650)", maxLength: 650, nullable: true),
                    EstimatedDuration = table.Column<string>(type: "char(5)", nullable: false),
                    EstimatedEnd = table.Column<string>(type: "char(5)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramacionesBomba", x => x.Code);
                    table.ForeignKey(
                        name: "FK_ProgramacionesBomba_BombasConcreto_PumpCode",
                        column: x => x.PumpCode,
                        principalSchema: "facturacion",
                        principalTable: "BombasConcreto",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProgramacionesBomba_Clientes_ClienteCode",
                        column: x => x.ClienteCode,
                        principalSchema: "facturacion",
                        principalTable: "Clientes",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProgramacionesBomba_ElementosConcreto_ElementoCode",
                        column: x => x.ElementoCode,
                        principalSchema: "facturacion",
                        principalTable: "ElementosConcreto",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProgramacionesBomba_FrecuenciasDespacho_FrequencyCode",
                        column: x => x.FrequencyCode,
                        principalSchema: "facturacion",
                        principalTable: "FrecuenciasDespacho",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProgramacionesBomba_Obras_ClienteCode_ObraCode",
                        columns: x => new { x.ClienteCode, x.ObraCode },
                        principalSchema: "facturacion",
                        principalTable: "Obras",
                        principalColumns: new[] { "ClienteCode", "Code" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProgramacionesBomba_Trabajadores_CoordinatorCode",
                        column: x => x.CoordinatorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesConcreto_CoordinatorCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto",
                column: "CoordinatorCode");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesConcreto_FrequencyCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto",
                column: "FrequencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Obras_CuadranteCode",
                schema: "facturacion",
                table: "Obras",
                column: "CuadranteCode");

            migrationBuilder.CreateIndex(
                name: "IX_BombasConcreto_TipoBombaCode",
                schema: "facturacion",
                table: "BombasConcreto",
                column: "TipoBombaCode");

            migrationBuilder.CreateIndex(
                name: "IX_CuadrantesZonaPlanta_PlantCode",
                schema: "facturacion",
                table: "CuadrantesZonaPlanta",
                column: "PlantCode");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajoVentaSaldos_OriginCode",
                schema: "facturacion",
                table: "OrdenesTrabajoVentaSaldos",
                column: "OriginCode");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajoVentaSaldos_SaldoOrdenTrabajoCode",
                schema: "facturacion",
                table: "OrdenesTrabajoVentaSaldos",
                column: "SaldoOrdenTrabajoCode");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesBomba_ClienteCode_ObraCode",
                schema: "facturacion",
                table: "ProgramacionesBomba",
                columns: new[] { "ClienteCode", "ObraCode" });

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesBomba_CoordinatorCode",
                schema: "facturacion",
                table: "ProgramacionesBomba",
                column: "CoordinatorCode");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesBomba_ElementoCode",
                schema: "facturacion",
                table: "ProgramacionesBomba",
                column: "ElementoCode");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesBomba_FrequencyCode",
                schema: "facturacion",
                table: "ProgramacionesBomba",
                column: "FrequencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesBomba_ProgramDate",
                schema: "facturacion",
                table: "ProgramacionesBomba",
                column: "ProgramDate");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesBomba_PumpCode",
                schema: "facturacion",
                table: "ProgramacionesBomba",
                column: "PumpCode");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramacionesBomba_Status",
                schema: "facturacion",
                table: "ProgramacionesBomba",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_Obras_CuadrantesZona_CuadranteCode",
                schema: "facturacion",
                table: "Obras",
                column: "CuadranteCode",
                principalSchema: "facturacion",
                principalTable: "CuadrantesZona",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProgramacionesConcreto_CoordinadoresDespacho_CoordinatorCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto",
                column: "CoordinatorCode",
                principalSchema: "facturacion",
                principalTable: "CoordinadoresDespacho",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProgramacionesConcreto_FrecuenciasDespacho_FrequencyCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto",
                column: "FrequencyCode",
                principalSchema: "facturacion",
                principalTable: "FrecuenciasDespacho",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Obras_CuadrantesZona_CuadranteCode",
                schema: "facturacion",
                table: "Obras");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgramacionesConcreto_CoordinadoresDespacho_CoordinatorCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgramacionesConcreto_FrecuenciasDespacho_FrequencyCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto");

            migrationBuilder.DropTable(
                name: "CoordinadoresDespacho",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "CuadrantesZonaPlanta",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "GuiasRemisionVentaTiempos",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "OrdenesTrabajoVentaSaldos",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "ProgramacionesBomba",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "ProgramacionesConcretoTiemposBomba",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "CuadrantesZona",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "BombasConcreto",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "FrecuenciasDespacho",
                schema: "facturacion");

            migrationBuilder.DropTable(
                name: "TiposBomba",
                schema: "facturacion");

            migrationBuilder.DropIndex(
                name: "IX_ProgramacionesConcreto_CoordinatorCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto");

            migrationBuilder.DropIndex(
                name: "IX_ProgramacionesConcreto_FrequencyCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto");

            migrationBuilder.DropIndex(
                name: "IX_Obras_CuadranteCode",
                schema: "facturacion",
                table: "Obras");

            migrationBuilder.DropColumn(
                name: "PendienteDol",
                schema: "contabilidad",
                table: "DocumentosCompra");

            migrationBuilder.DropColumn(
                name: "BrickKilnNumber",
                schema: "facturacion",
                table: "ProgramacionesOtros");

            migrationBuilder.DropColumn(
                name: "CoordinatorCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto");

            migrationBuilder.DropColumn(
                name: "FrequencyCode",
                schema: "facturacion",
                table: "ProgramacionesConcreto");

            migrationBuilder.DropColumn(
                name: "CuadranteCode",
                schema: "facturacion",
                table: "Obras");

            migrationBuilder.DropColumn(
                name: "PagadoDol",
                schema: "contabilidad",
                table: "DocumentosCompra");

            migrationBuilder.DropColumn(
                name: "TotalDol",
                schema: "contabilidad",
                table: "DocumentosCompra");

            migrationBuilder.DropColumn(
                name: "MontoDol",
                schema: "contabilidad",
                table: "ChequesVariosLineas");

            migrationBuilder.DropColumn(
                name: "TipoCambio",
                schema: "contabilidad",
                table: "ChequesVariosLineas");

            migrationBuilder.DropColumn(
                name: "MonedaCode",
                schema: "contabilidad",
                table: "ChequesVarios");

            migrationBuilder.DropColumn(
                name: "TipoCambio",
                schema: "contabilidad",
                table: "ChequesVarios");

            migrationBuilder.DropColumn(
                name: "TotalDol",
                schema: "contabilidad",
                table: "ChequesVarios");
        }
    }
}
