using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestãoPortuaria.Migrations
{
    /// <inheritdoc />
    public partial class ConfigurandoOperacoesPortuarias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Funcionario",
                columns: table => new
                {
                    CPF = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NomeFuncionario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmailFuncionario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CargoFuncionario = table.Column<int>(type: "int", nullable: false),
                    dataContratacao = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SituacaoFuncionario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Funcionario", x => x.CPF);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Funcionario");
        }
    }
}
