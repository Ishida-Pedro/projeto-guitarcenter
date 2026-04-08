using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace crudcomdb.Migrations
{
    /// <inheritdoc />
    public partial class ComplementoDadosGuitarra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ImagemUrl",
                table: "Guitarras",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Escala",
                table: "Guitarras",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MadeiraCorpo",
                table: "Guitarras",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MaterialBraco",
                table: "Guitarras",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PerfilBraco",
                table: "Guitarras",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Escala",
                table: "Guitarras");

            migrationBuilder.DropColumn(
                name: "MadeiraCorpo",
                table: "Guitarras");

            migrationBuilder.DropColumn(
                name: "MaterialBraco",
                table: "Guitarras");

            migrationBuilder.DropColumn(
                name: "PerfilBraco",
                table: "Guitarras");

            migrationBuilder.AlterColumn<string>(
                name: "ImagemUrl",
                table: "Guitarras",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
