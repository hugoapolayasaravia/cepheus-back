using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RRHH7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsistenciaDias",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    WeekCode = table.Column<string>(type: "char(2)", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    EntryMark = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    ExitMark = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    EarlyEntryAuthorized = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    LateToleranceMinutes = table.Column<int>(type: "int", nullable: false),
                    OvertimeDiscountMinutes = table.Column<int>(type: "int", nullable: false),
                    DiscountLunch = table.Column<bool>(type: "bit", nullable: false),
                    DiscountDinner = table.Column<bool>(type: "bit", nullable: false),
                    ForceScheduledExit = table.Column<bool>(type: "bit", nullable: false),
                    IsRestPermission = table.Column<bool>(type: "bit", nullable: false),
                    IsCompensated = table.Column<bool>(type: "bit", nullable: false),
                    MotivoDiaCode = table.Column<string>(type: "char(2)", nullable: true),
                    AdjustedEntry = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    AdjustedExit = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsistenciaDias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsistenciaDias_Trabajadores_TrabajadorCode",
                        column: x => x.TrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HorasSemanaTrabajador",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    WeekCode = table.Column<string>(type: "char(2)", nullable: false),
                    TrabajadorCode = table.Column<string>(type: "char(5)", nullable: false),
                    OrdinaryHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Overtime25Hours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Overtime35Hours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Overtime40Hours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RestHolidayHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CompensatedHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DaysWorked = table.Column<int>(type: "int", nullable: false),
                    Dominical = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorasSemanaTrabajador", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorasSemanaTrabajador_Trabajadores_TrabajadorCode",
                        column: x => x.TrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "Trabajadores",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciaDias_Year_WeekCode",
                schema: "rrhh",
                table: "AsistenciaDias",
                columns: new[] { "Year", "WeekCode" });

            migrationBuilder.CreateIndex(
                name: "UX_AsistenciaDias_Trabajador_Fecha",
                schema: "rrhh",
                table: "AsistenciaDias",
                columns: new[] { "TrabajadorCode", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HorasSemanaTrabajador_TrabajadorCode",
                schema: "rrhh",
                table: "HorasSemanaTrabajador",
                column: "TrabajadorCode");

            migrationBuilder.CreateIndex(
                name: "UX_HorasSemanaTrabajador_Semana_Trabajador",
                schema: "rrhh",
                table: "HorasSemanaTrabajador",
                columns: new[] { "Year", "WeekCode", "TrabajadorCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsistenciaDias",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "HorasSemanaTrabajador",
                schema: "rrhh");
        }
    }
}
