using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sistema_Biblioteca.Migrations
{
    /// <inheritdoc />
    public partial class IndiceUnicoEmprestimoAtivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Emprestimo_ExemplarID",
                table: "Emprestimo");

            migrationBuilder.CreateIndex(
                name: "IX_Emprestimo_ExemplarID_Ativo",
                table: "Emprestimo",
                column: "ExemplarID",
                unique: true,
                filter: "ExemplarID IS NOT NULL AND DataDevolucaoReal IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Emprestimo_ExemplarID_Ativo",
                table: "Emprestimo");

            migrationBuilder.CreateIndex(
                name: "IX_Emprestimo_ExemplarID",
                table: "Emprestimo",
                column: "ExemplarID");
        }
    }
}
