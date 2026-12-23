using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Facturacion2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AbsolvedAt",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AbsolvedBy",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AbsolvedNote",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalIndicator",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalNote",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaptureSourceCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientClassCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientTypeCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ParalyzedAt",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParalyzedBy",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParalyzedNote",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrintTemplateCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProjectDesigner",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(90)",
                maxLength: 90,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchaseAcceptedCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchaseRejectedCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefAddress",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefContact",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefNote",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefPhone",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefProcessDate",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefTecnicoCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefVisitDate",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResumedAt",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResumedBy",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResumedNote",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlabSystemCode",
                schema: "facturacion",
                table: "Cotizaciones",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CotizacionesAcciones",
                schema: "facturacion",
                columns: table => new
                {
                    NegocioCode = table.Column<string>(type: "char(2)", nullable: false),
                    Year = table.Column<string>(type: "char(4)", nullable: false),
                    Month = table.Column<string>(type: "char(2)", nullable: false),
                    Code = table.Column<string>(type: "char(8)", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserLogin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 33),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CotizacionesAcciones", x => new { x.NegocioCode, x.Year, x.Month, x.Code, x.Sequence });
                    table.ForeignKey(
                        name: "FK_CotizacionesAcciones_Cotizaciones_NegocioCode_Year_Month_Code",
                        columns: x => new { x.NegocioCode, x.Year, x.Month, x.Code },
                        principalSchema: "facturacion",
                        principalTable: "Cotizaciones",
                        principalColumns: new[] { "NegocioCode", "Year", "Month", "Code" },
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CotizacionesAcciones",
                schema: "facturacion");

            migrationBuilder.DropColumn(
                name: "AbsolvedAt",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "AbsolvedBy",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "AbsolvedNote",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ApprovalIndicator",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ApprovalNote",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "CaptureSourceCode",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ClientClassCode",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ClientTypeCode",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ParalyzedAt",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ParalyzedBy",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ParalyzedNote",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "PrintTemplateCode",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ProjectDesigner",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "PurchaseAcceptedCode",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "PurchaseRejectedCode",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RefAddress",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RefContact",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RefNote",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RefPhone",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RefProcessDate",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RefTecnicoCode",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RefVisitDate",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ResumedAt",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ResumedBy",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "ResumedNote",
                schema: "facturacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "SlabSystemCode",
                schema: "facturacion",
                table: "Cotizaciones");
        }
    }
}
