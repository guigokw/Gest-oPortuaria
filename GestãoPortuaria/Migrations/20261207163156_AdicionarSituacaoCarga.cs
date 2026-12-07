using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestãoPortuaria.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarSituacaoCarga : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "situacaoCarga",
                table: "Carga",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "situacaoCarga",
                table: "Carga");
        }
    }
}
