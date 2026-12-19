using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RRHH2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AfpTasas",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AfpCode = table.Column<string>(type: "char(3)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "date", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "date", nullable: true),
                    MandatoryContribution = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    DisabilityInsurance = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    VariableCommission = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    FixedCommission = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BalanceCommission = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AfpTasas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AfpTasas_Afps_AfpCode",
                        column: x => x.AfpCode,
                        principalSchema: "rrhh",
                        principalTable: "Afps",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conceptos",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(5)", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", nullable: false),
                    ShortName = table.Column<string>(type: "varchar(20)", nullable: true),
                    AffectsCts = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AffectsVacation = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AffectsGratification = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsProfitShare = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conceptos", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "ControlesFijos",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(3)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    CalculationType = table.Column<string>(type: "char(1)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlesFijos", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "FormulasPlanilla",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(3)", nullable: false),
                    FormulaType = table.Column<string>(type: "char(3)", nullable: false),
                    TipoTrabajadorCode = table.Column<string>(type: "char(3)", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", nullable: false),
                    Expression = table.Column<string>(type: "varchar(4000)", nullable: false),
                    PeriodsValue = table.Column<int>(type: "int", nullable: false),
                    AccountCode = table.Column<string>(type: "varchar(20)", nullable: true),
                    AnnexCode = table.Column<string>(type: "varchar(10)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormulasPlanilla", x => x.Code);
                    table.ForeignKey(
                        name: "FK_FormulasPlanilla_TiposTrabajador_TipoTrabajadorCode",
                        column: x => x.TipoTrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "TiposTrabajador",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MotivosDia",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(2)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Abbreviation = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MotivosDia", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "RentaQuintaTramos",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    FromUit = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    ToUit = table.Column<decimal>(type: "decimal(9,2)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentaQuintaTramos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposConcepto",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(4)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposConcepto", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "TiposPlanilla",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(1)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HoursPerPeriod = table.Column<decimal>(type: "decimal(6,2)", nullable: false, defaultValue: 0m),
                    DaysPerPeriod = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPlanilla", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "TopesHorasOrdinarias",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(2)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Hours = table.Column<decimal>(type: "decimal(6,2)", nullable: false, defaultValue: 0m),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopesHorasOrdinarias", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "VariablesPlanilla",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(3)", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", nullable: false),
                    Kind = table.Column<string>(type: "char(1)", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    ConceptType = table.Column<string>(type: "char(1)", nullable: true),
                    Definition = table.Column<string>(type: "varchar(1000)", nullable: true),
                    AvailableInPayroll = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AvailableInCts = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AvailableInGratification = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariablesPlanilla", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "ConceptosAfectaciones",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConceptoCode = table.Column<string>(type: "char(5)", nullable: false),
                    Side = table.Column<string>(type: "char(1)", nullable: false),
                    AfectoConceptoCode = table.Column<string>(type: "char(5)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosAfectaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConceptosAfectaciones_Conceptos_AfectoConceptoCode",
                        column: x => x.AfectoConceptoCode,
                        principalSchema: "rrhh",
                        principalTable: "Conceptos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConceptosAfectaciones_Conceptos_ConceptoCode",
                        column: x => x.ConceptoCode,
                        principalSchema: "rrhh",
                        principalTable: "Conceptos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConceptosTiposTrabajador",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoTrabajadorCode = table.Column<string>(type: "char(3)", nullable: false),
                    ConceptoCode = table.Column<string>(type: "char(5)", nullable: false),
                    AccountCode = table.Column<string>(type: "varchar(20)", nullable: true),
                    AnnexCode = table.Column<string>(type: "varchar(10)", nullable: true),
                    IsFixedIncome = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    SecondarySortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptosTiposTrabajador", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConceptosTiposTrabajador_Conceptos_ConceptoCode",
                        column: x => x.ConceptoCode,
                        principalSchema: "rrhh",
                        principalTable: "Conceptos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConceptosTiposTrabajador_TiposTrabajador_TipoTrabajadorCode",
                        column: x => x.TipoTrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "TiposTrabajador",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ControlesFijosValores",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlFijoCode = table.Column<string>(type: "char(3)", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "date", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlesFijosValores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ControlesFijosValores_ControlesFijos_ControlFijoCode",
                        column: x => x.ControlFijoCode,
                        principalSchema: "rrhh",
                        principalTable: "ControlesFijos",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RentaQuintaParametros",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    TipoPlanillaCode = table.Column<string>(type: "char(1)", nullable: false),
                    UitAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PeriodsPerYear = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentaQuintaParametros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentaQuintaParametros_TiposPlanilla_TipoPlanillaCode",
                        column: x => x.TipoPlanillaCode,
                        principalSchema: "rrhh",
                        principalTable: "TiposPlanilla",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AfpTasas_AfpCode",
                schema: "rrhh",
                table: "AfpTasas",
                column: "AfpCode");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosAfectaciones_AfectoConceptoCode",
                schema: "rrhh",
                table: "ConceptosAfectaciones",
                column: "AfectoConceptoCode");

            migrationBuilder.CreateIndex(
                name: "UX_ConceptosAfectaciones_ConceptoCode_Side_AfectoConceptoCode",
                schema: "rrhh",
                table: "ConceptosAfectaciones",
                columns: new[] { "ConceptoCode", "Side", "AfectoConceptoCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConceptosTiposTrabajador_ConceptoCode",
                schema: "rrhh",
                table: "ConceptosTiposTrabajador",
                column: "ConceptoCode");

            migrationBuilder.CreateIndex(
                name: "UX_ConceptosTiposTrabajador_TipoTrabajadorCode_ConceptoCode",
                schema: "rrhh",
                table: "ConceptosTiposTrabajador",
                columns: new[] { "TipoTrabajadorCode", "ConceptoCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ControlesFijosValores_ControlFijoCode",
                schema: "rrhh",
                table: "ControlesFijosValores",
                column: "ControlFijoCode");

            migrationBuilder.CreateIndex(
                name: "IX_FormulasPlanilla_TipoTrabajadorCode",
                schema: "rrhh",
                table: "FormulasPlanilla",
                column: "TipoTrabajadorCode");

            migrationBuilder.CreateIndex(
                name: "IX_RentaQuintaParametros_TipoPlanillaCode",
                schema: "rrhh",
                table: "RentaQuintaParametros",
                column: "TipoPlanillaCode");

            migrationBuilder.CreateIndex(
                name: "UX_RentaQuintaParametros_Year_TipoPlanillaCode",
                schema: "rrhh",
                table: "RentaQuintaParametros",
                columns: new[] { "Year", "TipoPlanillaCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_RentaQuintaTramos_Year_Sequence",
                schema: "rrhh",
                table: "RentaQuintaTramos",
                columns: new[] { "Year", "Sequence" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AfpTasas",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "ConceptosAfectaciones",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "ConceptosTiposTrabajador",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "ControlesFijosValores",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "FormulasPlanilla",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "MotivosDia",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "RentaQuintaParametros",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "RentaQuintaTramos",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "TiposConcepto",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "TopesHorasOrdinarias",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "VariablesPlanilla",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "Conceptos",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "ControlesFijos",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "TiposPlanilla",
                schema: "rrhh");
        }
    }
}
