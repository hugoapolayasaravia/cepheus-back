using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cepheus.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RRHH5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubAreaCode",
                schema: "rrhh",
                table: "trabajador_laboral",
                type: "char(3)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SubAreas",
                schema: "rrhh",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(3)", nullable: false),
                    Name = table.Column<string>(type: "varchar(150)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubAreas", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "HorariosSubAreas",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubAreaCode = table.Column<string>(type: "char(3)", nullable: false),
                    HorarioCode = table.Column<string>(type: "char(3)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosSubAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorariosSubAreas_Horarios_HorarioCode",
                        column: x => x.HorarioCode,
                        principalSchema: "rrhh",
                        principalTable: "Horarios",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HorariosSubAreas_SubAreas_SubAreaCode",
                        column: x => x.SubAreaCode,
                        principalSchema: "rrhh",
                        principalTable: "SubAreas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubAreasHorasAl40",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubAreaCode = table.Column<string>(type: "char(3)", nullable: false),
                    StartTime = table.Column<string>(type: "varchar(5)", nullable: false),
                    EndTime = table.Column<string>(type: "varchar(5)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubAreasHorasAl40", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubAreasHorasAl40_SubAreas_SubAreaCode",
                        column: x => x.SubAreaCode,
                        principalSchema: "rrhh",
                        principalTable: "SubAreas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubAreasRefrigerios",
                schema: "rrhh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubAreaCode = table.Column<string>(type: "char(3)", nullable: false),
                    TipoTrabajadorCode = table.Column<string>(type: "char(3)", nullable: false),
                    HasLunch = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LunchMinutes = table.Column<int>(type: "int", nullable: false),
                    HasDinner = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DinnerMinutes = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubAreasRefrigerios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubAreasRefrigerios_SubAreas_SubAreaCode",
                        column: x => x.SubAreaCode,
                        principalSchema: "rrhh",
                        principalTable: "SubAreas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubAreasRefrigerios_TiposTrabajador_TipoTrabajadorCode",
                        column: x => x.TipoTrabajadorCode,
                        principalSchema: "rrhh",
                        principalTable: "TiposTrabajador",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_trabajador_laboral_SubAreaCode",
                schema: "rrhh",
                table: "trabajador_laboral",
                column: "SubAreaCode");

            migrationBuilder.CreateIndex(
                name: "IX_HorariosSubAreas_HorarioCode",
                schema: "rrhh",
                table: "HorariosSubAreas",
                column: "HorarioCode");

            migrationBuilder.CreateIndex(
                name: "UX_HorariosSubAreas_SubAreaCode_HorarioCode",
                schema: "rrhh",
                table: "HorariosSubAreas",
                columns: new[] { "SubAreaCode", "HorarioCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_SubAreasHorasAl40_SubAreaCode",
                schema: "rrhh",
                table: "SubAreasHorasAl40",
                column: "SubAreaCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubAreasRefrigerios_TipoTrabajadorCode",
                schema: "rrhh",
                table: "SubAreasRefrigerios",
                column: "TipoTrabajadorCode");

            migrationBuilder.CreateIndex(
                name: "UX_SubAreasRefrigerios_SubAreaCode_TipoTrabajadorCode",
                schema: "rrhh",
                table: "SubAreasRefrigerios",
                columns: new[] { "SubAreaCode", "TipoTrabajadorCode" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_trabajador_laboral_SubAreas_SubAreaCode",
                schema: "rrhh",
                table: "trabajador_laboral",
                column: "SubAreaCode",
                principalSchema: "rrhh",
                principalTable: "SubAreas",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_trabajador_laboral_SubAreas_SubAreaCode",
                schema: "rrhh",
                table: "trabajador_laboral");

            migrationBuilder.DropTable(
                name: "HorariosSubAreas",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "SubAreasHorasAl40",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "SubAreasRefrigerios",
                schema: "rrhh");

            migrationBuilder.DropTable(
                name: "SubAreas",
                schema: "rrhh");

            migrationBuilder.DropIndex(
                name: "IX_trabajador_laboral_SubAreaCode",
                schema: "rrhh",
                table: "trabajador_laboral");

            migrationBuilder.DropColumn(
                name: "SubAreaCode",
                schema: "rrhh",
                table: "trabajador_laboral");
        }
    }
}
