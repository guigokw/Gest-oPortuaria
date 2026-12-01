using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestãoPortuaria.Migrations
{
    /// <inheritdoc />
    public partial class Adicionando2ClassesEConfigurandoControllersComScaffoldingERegrasDeNegocio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Embarcacao",
                table: "Embarcacao");

            migrationBuilder.DropColumn(
                name: "IdEmbarcacao",
                table: "Embarcacao");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Embarcacao",
                table: "Embarcacao",
                column: "numeroIMO");

            migrationBuilder.CreateTable(
                name: "Atracacao",
                columns: table => new
                {
                    idAtracacao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImoEmbarcacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    idBerco = table.Column<int>(type: "int", nullable: false),
                    dataAtracacaoPrevistoChegada = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    dataAtracacaoReaisChegada = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    dataAtracacaoPrevistoSaida = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    dataAtracacaoReaisSaida = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    situacaoAtracacao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atracacao", x => x.idAtracacao);
                });

            migrationBuilder.CreateTable(
                name: "Berco",
                columns: table => new
                {
                    IdBerco = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nomeBerco = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    comprimentoBerco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    profundidadeBerco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    caladoMaximoPermitido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    tipoOperacaoBerco = table.Column<int>(type: "int", nullable: false),
                    situacaoOperacionalBerco = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Berco", x => x.IdBerco);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Embarcacao_numeroIMO",
                table: "Embarcacao",
                column: "numeroIMO",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Atracacao");

            migrationBuilder.DropTable(
                name: "Berco");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Embarcacao",
                table: "Embarcacao");

            migrationBuilder.DropIndex(
                name: "IX_Embarcacao_numeroIMO",
                table: "Embarcacao");

            migrationBuilder.AddColumn<int>(
                name: "IdEmbarcacao",
                table: "Embarcacao",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Embarcacao",
                table: "Embarcacao",
                column: "IdEmbarcacao");
        }
    }
}
