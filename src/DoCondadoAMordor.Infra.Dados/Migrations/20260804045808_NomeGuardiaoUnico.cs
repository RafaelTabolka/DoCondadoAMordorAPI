using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoCondadoAMordor.Infra.Dados.Migrations
{
    /// <inheritdoc />
    public partial class NomeGuardiaoUnico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TB_Guardioes_NomeGuardiao",
                table: "TB_Guardioes",
                column: "NomeGuardiao",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TB_Guardioes_NomeGuardiao",
                table: "TB_Guardioes");
        }
    }
}
