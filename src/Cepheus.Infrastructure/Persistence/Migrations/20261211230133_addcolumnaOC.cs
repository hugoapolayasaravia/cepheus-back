using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addcolumnaOC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CorreoEnviadoA",
                schema: "logistica",
                table: "OrdenesCompra",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CorreoEnviadoAt",
                schema: "logistica",
                table: "OrdenesCompra",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CorreoEnviadoPor",
                schema: "logistica",
                table: "OrdenesCompra",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoAnulacion",
                schema: "logistica",
                table: "OrdenesCompra",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorreoEnviadoA",
                schema: "logistica",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "CorreoEnviadoAt",
                schema: "logistica",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "CorreoEnviadoPor",
                schema: "logistica",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "MotivoAnulacion",
                schema: "logistica",
                table: "OrdenesCompra");
        }
    }
}
