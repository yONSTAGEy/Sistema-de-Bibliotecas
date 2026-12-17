using System.ComponentModel.DataAnnotations;
using Biblioteca.Models;

namespace Biblioteca.Models;

public class LivroCriacaoDTO
{
    [Required]
    [MinLength(1)]
    public string Titulo { get; set; } = string.Empty;
    [Required]
    [MinLength(1)]
    public List<string> Autores { get; set; } = new();

    [Range(1000, 9999)]
    public int Ano { get; set; }
}
