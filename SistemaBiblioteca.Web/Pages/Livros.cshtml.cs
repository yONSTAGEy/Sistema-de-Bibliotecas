using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;

namespace SistemaBiblioteca.Web.Pages;

public class LivrosModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public LivrosModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public ResultadoPaginado Resultado { get; private set; } = new();

    public string? Erro { get; private set; }

    [BindProperty(SupportsGet = true)]
    public string? Titulo { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Autor { get; set; }

    [BindProperty(SupportsGet = true)]
    public int Pagina { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public bool? Disponivel { get; set; }

    public async Task OnGetAsync()
    {
        if (Pagina < 1)
        {
            Pagina = 1;
        }

        var Client = _httpClientFactory.CreateClient("BibliotecaAPI");

        var parametros = new Dictionary<string, string?>
        {
            ["page"] = Pagina.ToString(),
            ["pageSize"] = "8"
        };

        if (!string.IsNullOrWhiteSpace(Titulo))
        {
            parametros["titulo"] = Titulo;
        }

        if (!string.IsNullOrWhiteSpace(Autor))
        {
            parametros["autor"] = Autor;
        }

        if (Disponivel.HasValue)
        {
            parametros["disponivel"] = Disponivel.Value.ToString().ToLowerInvariant();
        }

        var url = QueryHelpers.AddQueryString("api/livros", parametros);

        try
        {
            Resultado = await Client.GetFromJsonAsync<ResultadoPaginado>(url) ?? new ResultadoPaginado();
        }

        catch (HttpRequestException)
        {
            Erro = "Não foi possível carregar os livros. Tente novamente mais tarde.";
        }
    }

    public async Task<IActionResult> OnPostExcluirAsync(int livroID)
    {
        var client = _httpClientFactory.CreateClient("BibliotecaAPI");

        var resposta = await client.DeleteAsync($"api/livros/{livroID}");

        if (!resposta.IsSuccessStatusCode)
        {
            var detalhes = await resposta.Content.ReadAsStringAsync();

            Erro = $"Erro {(int)resposta.StatusCode}: {detalhes}";
            await OnGetAsync();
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
