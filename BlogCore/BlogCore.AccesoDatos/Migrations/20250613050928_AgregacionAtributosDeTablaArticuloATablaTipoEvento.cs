using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregacionAtributosDeTablaArticuloATablaTipoEvento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlImagen",
                table: "Articulo");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "TipoEvento",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FechaCreacion",
                table: "TipoEvento",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UrlImagen",
                table: "TipoEvento",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "TipoEvento");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "TipoEvento");

            migrationBuilder.DropColumn(
                name: "UrlImagen",
                table: "TipoEvento");

            migrationBuilder.AddColumn<string>(
                name: "UrlImagen",
                table: "Articulo",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
