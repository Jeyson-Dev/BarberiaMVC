using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberiaMVC.Migrations;

/// <inheritdoc />
public partial class _20261217175340_AgregarCuentas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Cuentas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Cliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                FechaApertura = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaCierre = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cuentas", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Consumos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CuentaId = table.Column<int>(type: "int", nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                EsServicio = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Consumos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Consumos_Cuentas_CuentaId",
                    column: x => x.CuentaId,
                    principalTable: "Cuentas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Consumos_CuentaId",
            table: "Consumos",
            column: "CuentaId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Consumos");

        migrationBuilder.DropTable(
            name: "Cuentas");
    }
}
