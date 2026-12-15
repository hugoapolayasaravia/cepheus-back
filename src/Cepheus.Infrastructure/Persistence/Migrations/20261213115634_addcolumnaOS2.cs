using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnaOS2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesServicio_MotivosDevolucionArticulo_MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesServicio_MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.AddColumn<string>(
                name: "ComprobantePagoReferenciaCode",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "char(2)",
                fixedLength: true,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoDevolucionCode",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "char(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroReferencia",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_ComprobantePagoReferenciaCode",
                schema: "logistica",
                table: "OrdenesServicio",
                column: "ComprobantePagoReferenciaCode");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_MotivoDevolucionCode",
                schema: "logistica",
                table: "OrdenesServicio",
                column: "MotivoDevolucionCode");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesServicio_ComprobantesPago_ComprobantePagoReferenciaCode",
                schema: "logistica",
                table: "OrdenesServicio",
                column: "ComprobantePagoReferenciaCode",
                principalSchema: "comun",
                principalTable: "ComprobantesPago",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesServicio_MotivosDevolucionArticulo_MotivoDevolucionCode",
                schema: "logistica",
                table: "OrdenesServicio",
                column: "MotivoDevolucionCode",
                principalSchema: "logistica",
                principalTable: "MotivosDevolucionArticulo",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesServicio_ComprobantesPago_ComprobantePagoReferenciaCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesServicio_MotivosDevolucionArticulo_MotivoDevolucionCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesServicio_ComprobantePagoReferenciaCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesServicio_MotivoDevolucionCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "ComprobantePagoReferenciaCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "MotivoDevolucionCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "NumeroReferencia",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio",
                column: "MotivoCode");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesServicio_MotivosDevolucionArticulo_MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio",
                column: "MotivoCode",
                principalSchema: "logistica",
                principalTable: "MotivosDevolucionArticulo",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
