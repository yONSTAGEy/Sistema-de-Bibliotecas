using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Biblioteca.Models;

public class Livro
{
    public int ID { get; set; }
    public int Ano { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public ICollection<Autor> Autores { get; set; } = new List<Autor>();

    [NotMapped]
    public bool Disponivel { get; set; }

    [JsonIgnore]
    public ICollection<Exemplar> Exemplares { get; set; } = new List<Exemplar>();

    [NotMapped]
    public int QuantidadeExemplares { get; set; }
    [NotMapped]
    public int QuantidadeExemplaresDisponiveis { get; set; }
}
