using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompraApi.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Comprat",
                table: "Items",
                newName: "Adquirit");

            migrationBuilder.RenameColumn(
                name: "Categoria",
                table: "Items",
                newName: "TipusQuantitat");

            migrationBuilder.RenameColumn(
                name: "Cantitat",
                table: "Items",
                newName: "Quantitat");

            migrationBuilder.AddColumn<float>(
                name: "Preu",
                table: "Items",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Preu",
                table: "Items");

            migrationBuilder.RenameColumn(
                name: "TipusQuantitat",
                table: "Items",
                newName: "Categoria");

            migrationBuilder.RenameColumn(
                name: "Quantitat",
                table: "Items",
                newName: "Cantitat");

            migrationBuilder.RenameColumn(
                name: "Adquirit",
                table: "Items",
                newName: "Comprat");
        }
    }
}
