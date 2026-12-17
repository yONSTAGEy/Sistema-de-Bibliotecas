using System.Text.Json.Serialization;

namespace Biblioteca.Models;

public class Emprestimo
{
    public int ID { get; set; }
    public int LivroID { get; set; }
    public int UsuarioID { get; set; }
    public int? ExemplarID { get; set; }
    public Exemplar? Exemplar { get; set; }

    [JsonIgnore]
    public Livro Livros { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
    public DateTime DataEmprestimo { get; set; }
    public DateTime DataDevolucaoPrevista { get; set; }
    public DateTime? DataDevolucaoReal { get; set; }

    public decimal CalcularMulta()
    {
        DateTime dataReferencia =
            DataDevolucaoReal?.Date ?? DateTime.Today;

        int diasAtraso = (dataReferencia - DataDevolucaoPrevista.Date).Days;

        if (diasAtraso <= 0)
        {
            return 0m;
        }

        return diasAtraso * 2m;
    }

    public bool EstaAtrasado()
    {
        return DateTime.Today > DataDevolucaoPrevista.Date && DataDevolucaoReal == null;

    }
}
