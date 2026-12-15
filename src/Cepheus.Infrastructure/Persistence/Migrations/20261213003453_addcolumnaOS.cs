using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnaOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CorreoEnviadoA",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CorreoEnviadoAt",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CorreoEnviadoPor",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacturarA",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoAnulacion",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio",
                type: "char(2)",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesServicio_MotivosDevolucionArticulo_MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesServicio_MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "CorreoEnviadoA",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "CorreoEnviadoAt",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "CorreoEnviadoPor",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "FacturarA",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "MotivoAnulacion",
                schema: "logistica",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "MotivoCode",
                schema: "logistica",
                table: "OrdenesServicio");
        }
    }
}
