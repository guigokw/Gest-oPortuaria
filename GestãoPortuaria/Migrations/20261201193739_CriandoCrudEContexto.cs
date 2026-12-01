using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestãoPortuaria.Migrations
{
    /// <inheritdoc />
    public partial class CriandoCrudEContexto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Embarcacao",
                columns: table => new
                {
                    IdEmbarcacao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeEmbarcacao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    numeroIMO = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    bandeira = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoEmbarcacao = table.Column<int>(type: "int", nullable: false),
                    capacidadeCarga = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    comprimento = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    calado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    situacaoOperacional = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Embarcacao", x => x.IdEmbarcacao);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Embarcacao");
        }
    }
}
