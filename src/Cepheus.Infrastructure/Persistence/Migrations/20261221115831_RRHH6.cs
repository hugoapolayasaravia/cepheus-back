using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RRHH6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HorariosSemanaTrabajador",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    WeekCode = table.Column<string>(type: "char(2)", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    HorarioCode = table.Column<string>(type: "char(3)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosSemanaTrabajador", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorariosSemanaTrabajador_Horarios_HorarioCode",
                        column: x => x.HorarioCode,
                        principalSchema: "rrhh",
                        principalTable: "Horarios",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HorariosSemanaTrabajador_Trabajadores_TrabajadorCode",
                        column: x => x.TrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HorariosSemanaTrabajador_HorarioCode",
                schema: "rrhh",
                table: "HorariosSemanaTrabajador",
                column: "HorarioCode");

            migrationBuilder.CreateIndex(
                name: "IX_HorariosSemanaTrabajador_TrabajadorCode",
                schema: "rrhh",
                table: "HorariosSemanaTrabajador",
                column: "TrabajadorCode");

            migrationBuilder.CreateIndex(
                name: "UX_HorariosSemanaTrabajador_Semana_Trabajador",
                schema: "rrhh",
                table: "HorariosSemanaTrabajador",
                columns: new[] { "Year", "WeekCode", "TrabajadorCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HorariosSemanaTrabajador",
                schema: "rrhh");
        }
    }
}
