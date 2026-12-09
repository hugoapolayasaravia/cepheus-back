using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PLANIFICACOMPRAS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pln_articulo_param",
                schema: "logistica",
                columns: table => new
                {
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    ArticuloCode = table.Column<string>(type: "char(7)", nullable: false),
                    DescripcionArticulo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    UnidadCode = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    SubFamiliaCode = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    Metodo = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    TipoArticuloCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Abc = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    FabricanteCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LeadTimePactado = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: true),
                    LeadTimeReal = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: true),
                    ConsumoProm3 = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    ConsumoProm12 = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    ConsumoPromUsado = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    DesviacionConsumo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    StockSeguridad = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    PuntoPedido = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    StockMinimo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    StockMaximo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    LoteCompra = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    MultiploCompra = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    PrecioPromedio = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    ProveedorCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    PlanificadorCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Origen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_articulo_param", x => new { x.PlantaCode, x.ArticuloCode });
                    table.ForeignKey(
                        name: "FK_pln_articulo_param_Articulos_ArticuloCode",
                        column: x => x.ArticuloCode,
                        principalSchema: "logistica",
                        principalTable: "Articulos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pln_articulo_param_Plantas_PlantaCode",
                        column: x => x.PlantaCode,
                        principalSchema: "comun",
                        principalTable: "Plantas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pln_config",
                schema: "logistica",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TipoDato = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Grupo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Editable = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_config", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "pln_consumo_hist",
                schema: "logistica",
                columns: table => new
                {
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    ArticuloCode = table.Column<string>(type: "char(7)", nullable: false),
                    PeriodCode = table.Column<string>(type: "char(6)", nullable: false),
                    Consumo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_consumo_hist", x => new { x.PlantaCode, x.ArticuloCode, x.PeriodCode });
                    table.ForeignKey(
                        name: "FK_pln_consumo_hist_Articulos_ArticuloCode",
                        column: x => x.ArticuloCode,
                        principalSchema: "logistica",
                        principalTable: "Articulos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pln_filtro",
                schema: "logistica",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    Metodo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Abc = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Familia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SubFamilia = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Proveedor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FamiliaExcluir = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SubFamiliaExcluir = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ArticuloDesde = table.Column<string>(type: "char(7)", nullable: true),
                    ArticuloHasta = table.Column<string>(type: "char(7)", nullable: true),
                    ConConsumo = table.Column<bool>(type: "bit", nullable: false),
                    ConStock = table.Column<bool>(type: "bit", nullable: false),
                    ConCompra = table.Column<bool>(type: "bit", nullable: false),
                    TodosActivos = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_filtro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pln_filtro_Plantas_PlantaCode",
                        column: x => x.PlantaCode,
                        principalSchema: "comun",
                        principalTable: "Plantas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pln_formula_concepto",
                schema: "logistica",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FormulaDefault = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_formula_concepto", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "pln_lead_time_hist",
                schema: "logistica",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    ArticuloCode = table.Column<string>(type: "char(7)", nullable: false),
                    OrdenCompraCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FechaCompra = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaPrimeraRecepcion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaUltimaRecepcion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CantidadComprada = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    CantidadRecibida = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    DiasLeadTime = table.Column<int>(type: "int", nullable: true),
                    EntregaParcial = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_lead_time_hist", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pln_lead_time_hist_Articulos_ArticuloCode",
                        column: x => x.ArticuloCode,
                        principalSchema: "logistica",
                        principalTable: "Articulos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pln_log",
                schema: "logistica",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: true),
                    CorridaId = table.Column<int>(type: "int", nullable: true),
                    ArticuloCode = table.Column<string>(type: "char(7)", nullable: true),
                    Origen = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pln_corrida",
                schema: "logistica",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantaCode = table.Column<string>(type: "char(2)", nullable: false),
                    PeriodCode = table.Column<string>(type: "char(6)", nullable: false),
                    NumeroProceso = table.Column<string>(type: "char(4)", nullable: false),
                    FechaCierre = table.Column<DateTime>(type: "date", nullable: false),
                    FactorColchon = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    MesesHistoria = table.Column<int>(type: "int", nullable: false),
                    NumComprasLeadTime = table.Column<int>(type: "int", nullable: false),
                    Politica = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ArticulosProcesados = table.Column<int>(type: "int", nullable: true),
                    ArticulosConSugerencia = table.Column<int>(type: "int", nullable: true),
                    LineasSugeridas = table.Column<int>(type: "int", nullable: true),
                    ImporteTotalSugerido = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Observacion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FiltroId = table.Column<int>(type: "int", nullable: true),
                    FiltroNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FiltroMetodo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_corrida", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pln_corrida_Plantas_PlantaCode",
                        column: x => x.PlantaCode,
                        principalSchema: "comun",
                        principalTable: "Plantas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pln_corrida_pln_filtro_FiltroId",
                        column: x => x.FiltroId,
                        principalSchema: "logistica",
                        principalTable: "pln_filtro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "pln_formula_opcion",
                schema: "logistica",
                columns: table => new
                {
                    ConceptoCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Code = table.Column<string>(type: "char(1)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Formula = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RequiereParametros = table.Column<bool>(type: "bit", nullable: false),
                    DescripcionParametros = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_formula_opcion", x => new { x.ConceptoCode, x.Code });
                    table.ForeignKey(
                        name: "FK_pln_formula_opcion_pln_formula_concepto_ConceptoCode",
                        column: x => x.ConceptoCode,
                        principalSchema: "logistica",
                        principalTable: "pln_formula_concepto",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pln_calculo",
                schema: "logistica",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CorridaId = table.Column<int>(type: "int", nullable: false),
                    ArticuloCode = table.Column<string>(type: "char(7)", nullable: false),
                    Metodo = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Abc = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    ConsumoPromedioUsado = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    ConsumoDiario = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    LeadTimeUsado = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    StockSeguridad = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PuntoPedido = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockMinimo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockMaximo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockActual = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockTransito = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockPrevisto = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    CantidadSugerida = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PrecioPromedio = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    ValorSugerido = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Disparo = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_calculo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pln_calculo_Articulos_ArticuloCode",
                        column: x => x.ArticuloCode,
                        principalSchema: "logistica",
                        principalTable: "Articulos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pln_calculo_pln_corrida_CorridaId",
                        column: x => x.CorridaId,
                        principalSchema: "logistica",
                        principalTable: "pln_corrida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pln_sugerencia",
                schema: "logistica",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CorridaId = table.Column<int>(type: "int", nullable: false),
                    NumeroOrden = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    ArticuloCode = table.Column<string>(type: "char(7)", nullable: false),
                    SubFamiliaCode = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    ProveedorCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    PlanificadorCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Metodo = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Abc = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    StockActual = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockTransito = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockPrevisto = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PuntoPedido = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockMinimo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    StockMaximo = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    CantidadSugerida = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PrecioPromedio = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    ValorSugerido = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    FechaGeneracion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEntregaEstimada = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_sugerencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pln_sugerencia_Articulos_ArticuloCode",
                        column: x => x.ArticuloCode,
                        principalSchema: "logistica",
                        principalTable: "Articulos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pln_sugerencia_pln_corrida_CorridaId",
                        column: x => x.CorridaId,
                        principalSchema: "logistica",
                        principalTable: "pln_corrida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pln_formula_parametro",
                schema: "logistica",
                columns: table => new
                {
                    ConceptoCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    OpcionCode = table.Column<string>(type: "char(1)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ValorDefault = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TipoDato = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Obligatorio = table.Column<bool>(type: "bit", nullable: false),
                    Origen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pln_formula_parametro", x => new { x.ConceptoCode, x.OpcionCode, x.Code });
                    table.ForeignKey(
                        name: "FK_pln_formula_parametro_pln_formula_opcion_ConceptoCode_OpcionCode",
                        columns: x => new { x.ConceptoCode, x.OpcionCode },
                        principalSchema: "logistica",
                        principalTable: "pln_formula_opcion",
                        principalColumns: new[] { "ConceptoCode", "Code" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_pln_articulo_param_ArticuloCode",
                schema: "logistica",
                table: "pln_articulo_param",
                column: "ArticuloCode");

            migrationBuilder.CreateIndex(
                name: "IX_pln_calculo_ArticuloCode",
                schema: "logistica",
                table: "pln_calculo",
                column: "ArticuloCode");

            migrationBuilder.CreateIndex(
                name: "UX_pln_calculo_Corrida_Articulo",
                schema: "logistica",
                table: "pln_calculo",
                columns: new[] { "CorridaId", "ArticuloCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pln_consumo_hist_ArticuloCode",
                schema: "logistica",
                table: "pln_consumo_hist",
                column: "ArticuloCode");

            migrationBuilder.CreateIndex(
                name: "IX_pln_corrida_FiltroId",
                schema: "logistica",
                table: "pln_corrida",
                column: "FiltroId");

            migrationBuilder.CreateIndex(
                name: "UX_pln_corrida_Proceso",
                schema: "logistica",
                table: "pln_corrida",
                columns: new[] { "PlantaCode", "PeriodCode", "NumeroProceso" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pln_filtro_Planta",
                schema: "logistica",
                table: "pln_filtro",
                columns: new[] { "PlantaCode", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_pln_lead_time_hist_Articulo",
                schema: "logistica",
                table: "pln_lead_time_hist",
                columns: new[] { "PlantaCode", "ArticuloCode" });

            migrationBuilder.CreateIndex(
                name: "IX_pln_lead_time_hist_ArticuloCode",
                schema: "logistica",
                table: "pln_lead_time_hist",
                column: "ArticuloCode");

            migrationBuilder.CreateIndex(
                name: "IX_pln_log_Planta_Fecha",
                schema: "logistica",
                table: "pln_log",
                columns: new[] { "PlantaCode", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_pln_sugerencia_ArticuloCode",
                schema: "logistica",
                table: "pln_sugerencia",
                column: "ArticuloCode");

            migrationBuilder.CreateIndex(
                name: "UX_pln_sugerencia_Corrida_Orden",
                schema: "logistica",
                table: "pln_sugerencia",
                columns: new[] { "CorridaId", "NumeroOrden" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pln_articulo_param",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_calculo",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_config",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_consumo_hist",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_formula_parametro",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_lead_time_hist",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_log",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_sugerencia",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_formula_opcion",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_corrida",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_formula_concepto",
                schema: "logistica");

            migrationBuilder.DropTable(
                name: "pln_filtro",
                schema: "logistica");
        }
    }
}
