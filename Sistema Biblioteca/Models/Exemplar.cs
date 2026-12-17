using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca.Models;

public class Exemplar
{
    public int ID {get; set;}
    public int LivroID {get; set;}
    public Livro Livro {get; set;} = null!;

    [NotMapped]
    public bool Disponivel {get; set;}
}
