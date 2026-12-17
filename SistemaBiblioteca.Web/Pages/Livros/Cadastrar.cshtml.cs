using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace SistemaBiblioteca.Web.Pages.Livros;

public class CadastrarModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CadastrarModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty]
    public LivroCriacaoDTO Livro { get; set; } = new();

    [BindProperty ]
    public string AutoresTexto { get; set; } = string.Empty;

    [BindProperty (SupportsGet = true)]
    public int Pagina {get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public string? Titulo {get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Autor {get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? Disponivel {get; set; }

    public string? Erro { get; set; }

    public void OnGet()
    {

    }

    public async Task<IActionResult> OnPostAsync()
    {
        Livro ??= new LivroCriacaoDTO();
        AutoresTexto ??= string.Empty;

        ModelState.Remove(nameof(AutoresTexto));

        Livro.Autores = AutoresTexto
        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(a => a.Trim())
        .Where(a => !string.IsNullOrWhiteSpace(a))
        .ToList();

        if (Livro.Autores.Count == 0)
        {
            ModelState.AddModelError(nameof(AutoresTexto), "Informe pelo menos um autor"
            );
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var client = _httpClientFactory.CreateClient("BibliotecaAPI");

        var resposta = await client.PostAsJsonAsync("api/livros", Livro);

        if (!resposta.IsSuccessStatusCode)
        {
            var detalhes = await resposta.Content.ReadAsStringAsync();

            Erro = $"Erro {(int)resposta.StatusCode}: {detalhes}";

            return Page();
        }

        return RedirectToPage("/Livros", new
        {
            Pagina,
            Titulo,
            Autor,
            Disponivel
        });
    }
}
