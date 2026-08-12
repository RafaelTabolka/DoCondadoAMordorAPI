using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoCondadoAMordor.Infra.Dados.Migrations
{
    /// <inheritdoc />
    public partial class ColunaDataPartidaTbExpedicao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataPartida",
                table: "TB_Expedicoes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataPartida",
                table: "TB_Expedicoes");
        }
    }
}
