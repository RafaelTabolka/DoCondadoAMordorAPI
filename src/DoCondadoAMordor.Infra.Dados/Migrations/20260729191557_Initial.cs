using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoCondadoAMordor.Infra.Dados.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_Companhias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeCompanhia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NomeLider = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TamanhoGrupo = table.Column<int>(type: "int", nullable: false),
                    Especialidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SituacaoCompanhia = table.Column<int>(type: "int", nullable: false),
                    StatusCompanhia = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_Companhias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TB_Guardioes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeGuardiao = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Senha = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_Guardioes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TB_Expedicoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeExpedicao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RegiaoOrigem = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RegiaoDestino = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ObjetivoMissao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NivelRiscoExpedicao = table.Column<int>(type: "int", nullable: false),
                    StatusExpedicao = table.Column<int>(type: "int", nullable: false),
                    CompanhiaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_Expedicoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TB_Expedicoes_TB_Companhias_CompanhiaId",
                        column: x => x.CompanhiaId,
                        principalTable: "TB_Companhias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TB_Companhias_NomeCompanhia",
                table: "TB_Companhias",
                column: "NomeCompanhia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TB_Expedicoes_CompanhiaId",
                table: "TB_Expedicoes",
                column: "CompanhiaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_Expedicoes");

            migrationBuilder.DropTable(
                name: "TB_Guardioes");

            migrationBuilder.DropTable(
                name: "TB_Companhias");
        }
    }
}
