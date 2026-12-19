using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RRHH4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasMeals",
                schema: "rrhh",
                table: "Horarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ScheduleType",
                schema: "rrhh",
                table: "Horarios",
                type: "char(3)",
                nullable: false,
                defaultValue: "001");

            migrationBuilder.AddColumn<string>(
                name: "TopeHorasOrdinariasCode",
                schema: "rrhh",
                table: "Horarios",
                type: "char(2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Feriados",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feriados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HorariosDias",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HorarioCode = table.Column<string>(type: "char(3)", nullable: false),
                    WeekDay = table.Column<int>(type: "int", nullable: false),
                    IsRestDay = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EntryTime = table.Column<string>(type: "varchar(5)", nullable: true),
                    ExitTime = table.Column<string>(type: "varchar(5)", nullable: true),
                    LunchStart = table.Column<string>(type: "varchar(5)", nullable: true),
                    LunchEnd = table.Column<string>(type: "varchar(5)", nullable: true),
                    DinnerStart = table.Column<string>(type: "varchar(5)", nullable: true),
                    DinnerEnd = table.Column<string>(type: "varchar(5)", nullable: true),
                    ToleranceMinutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosDias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorariosDias_Horarios_HorarioCode",
                        column: x => x.HorarioCode,
                        principalSchema: "rrhh",
                        principalTable: "Horarios",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SemanasPlanilla",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "char(2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SemanasPlanilla", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_TopeHorasOrdinariasCode",
                schema: "rrhh",
                table: "Horarios",
                column: "TopeHorasOrdinariasCode");

            migrationBuilder.CreateIndex(
                name: "UX_Feriados_Date",
                schema: "rrhh",
                table: "Feriados",
                column: "Date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_HorariosDias_HorarioCode_WeekDay",
                schema: "rrhh",
                table: "HorariosDias",
                columns: new[] { "HorarioCode", "WeekDay" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_SemanasPlanilla_Year_Code",
                schema: "rrhh",
                table: "SemanasPlanilla",
                columns: new[] { "Year", "Code" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Horarios_TopesHorasOrdinarias_TopeHorasOrdinariasCode",
                schema: "rrhh",
                table: "Horarios",
                column: "TopeHorasOrdinariasCode",
                principalSchema: "rrhh",
                principalTable: "TopesHorasOrdinarias",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Horarios_TopesHorasOrdinarias_TopeHorasOrdinariasCode",
                schema: "rrhh",
                table: "Horarios");

            migrationBuilder.DropTable(
                name: "Feriados",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "HorariosDias",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "SemanasPlanilla",
                schema: "rrhh");

            migrationBuilder.DropIndex(
                name: "IX_Horarios_TopeHorasOrdinariasCode",
                schema: "rrhh",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "HasMeals",
                schema: "rrhh",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "ScheduleType",
                schema: "rrhh",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "TopeHorasOrdinariasCode",
                schema: "rrhh",
                table: "Horarios");
        }
    }
}
