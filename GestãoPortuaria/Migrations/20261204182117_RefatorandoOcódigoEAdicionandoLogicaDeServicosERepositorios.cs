using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestãoPortuaria.Migrations
{
    /// <inheritdoc />
    public partial class RefatorandoOcódigoEAdicionandoLogicaDeServicosERepositorios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carga",
                columns: table => new
                {
                    idCarga = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    descricaoCarga = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    tipoCarga = table.Column<int>(type: "int", nullable: false),
                    pesoCarga = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    quantidadeCarga = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    unidadeMedida = table.Column<int>(type: "int", nullable: false),
                    origemCarga = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    destinoCarga = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cnpjEmpresa = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carga", x => x.idCarga);
                });

            migrationBuilder.CreateTable(
                name: "OperacaoPortuaria",
                columns: table => new
                {
                    idOperacaoPortuaria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tipoOperacaoPortuaria = table.Column<int>(type: "int", nullable: false),
                    IMOembarcacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    idAtracacao = table.Column<int>(type: "int", nullable: false),
                    idCarga = table.Column<int>(type: "int", nullable: false),
                    CpfFuncionario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dataHoraInicioOperacao = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    dataHoraFimOperacao = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    situacaoOperacaoPortuaria = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperacaoPortuaria", x => x.idOperacaoPortuaria);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Carga");

            migrationBuilder.DropTable(
                name: "OperacaoPortuaria");
        }
    }
}
