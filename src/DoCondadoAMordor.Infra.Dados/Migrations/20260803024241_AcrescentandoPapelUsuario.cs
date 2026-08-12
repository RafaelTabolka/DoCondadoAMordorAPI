using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoCondadoAMordor.Infra.Dados.Migrations
{
    /// <inheritdoc />
    public partial class AcrescentandoPapelUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Papel",
                table: "TB_Guardioes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Papel",
                table: "TB_Guardioes");
        }
    }
}
