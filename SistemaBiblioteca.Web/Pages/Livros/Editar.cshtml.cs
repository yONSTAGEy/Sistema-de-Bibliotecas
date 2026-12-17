using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace SistemaBiblioteca.Web.Pages.Livros;

public class EditarModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EditarModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty]
    public LivroCriacaoDTO Livro {get; set; } = new ();

    [BindProperty]
    public string AutoresTexto {get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public int ID {get; set; }

    [BindProperty(SupportsGet = true)]
    public int Pagina {get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Titulo {get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Autor {get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? Disponivel {get; set; }

    public string? Erro {get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var client = _httpClientFactory.CreateClient("BibliotecaAPI");

        var livro = await client.GetFromJsonAsync<Livro>($"api/livros/{ID}");

        if(livro == null)
        return NotFound();

            Livro.Titulo = livro.Titulo;
            Livro.Ano = livro.Ano;
            AutoresTexto = string.Join(", ", livro.Autores.Select(a => a.Nome));

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        Livro.Autores = AutoresTexto
        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(a => a.Trim())
        .Where(a => !string.IsNullOrWhiteSpace(a))
        .ToList();

        var client = _httpClientFactory.CreateClient("BibliotecaAPI");

        var resposta = await client.PutAsJsonAsync($"api/livros/{ID}", Livro);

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
