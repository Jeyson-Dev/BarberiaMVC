using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberiaMVC.Migrations;

/// <inheritdoc />
public partial class _20261214143439_PrimeraMigracion : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Gastos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Gastos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Productos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Imagen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Productos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Servicios",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Servicios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Ventas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                MontoOriginal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                MontoCobrado = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ventas", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Gastos");

        migrationBuilder.DropTable(
            name: "Productos");

        migrationBuilder.DropTable(
            name: "Servicios");

        migrationBuilder.DropTable(
            name: "Ventas");
    }
}
