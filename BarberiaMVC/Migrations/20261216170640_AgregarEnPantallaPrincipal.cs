using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberiaMVC.Migrations;

/// <inheritdoc />
public partial class _20261216170640_AgregarEnPantallaPrincipal : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "EnPantallaPrincipal",
            table: "Productos",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EnPantallaPrincipal",
            table: "Productos");
    }
}
