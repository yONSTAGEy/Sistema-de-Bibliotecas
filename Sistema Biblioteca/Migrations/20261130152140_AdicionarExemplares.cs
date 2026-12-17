using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sistema_Biblioteca.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarExemplares : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExemplarID",
                table: "Emprestimo",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Exemplares",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LivroID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exemplares", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Exemplares_Livros_LivroID",
                        column: x => x.LivroID,
                        principalTable: "Livros",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Emprestimo_ExemplarID",
                table: "Emprestimo",
                column: "ExemplarID");

            migrationBuilder.CreateIndex(
                name: "IX_Exemplares_LivroID",
                table: "Exemplares",
                column: "LivroID");

            migrationBuilder.AddForeignKey(
                name: "FK_Emprestimo_Exemplares_ExemplarID",
                table: "Emprestimo",
                column: "ExemplarID",
                principalTable: "Exemplares",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("""
                INSERT INTO Exemplares (ID, LivroID)
                SELECT ID, LivroID
                FROM Emprestimo;

                UPDATE Emprestimo
                SET ExemplarID = ID;

                INSERT INTO Exemplares (LivroID)
                SELECT l.ID
                FROM Livros l
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM Emprestimo e
                    WHERE e.LivroID = l.ID
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Emprestimo_Exemplares_ExemplarID",
                table: "Emprestimo");

            migrationBuilder.DropTable(
                name: "Exemplares");

            migrationBuilder.DropIndex(
                name: "IX_Emprestimo_ExemplarID",
                table: "Emprestimo");

            migrationBuilder.DropColumn(
                name: "ExemplarID",
                table: "Emprestimo");
        }
    }
}
