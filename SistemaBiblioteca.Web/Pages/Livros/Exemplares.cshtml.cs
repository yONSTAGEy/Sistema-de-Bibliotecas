using Biblioteca.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SistemaBiblioteca.Web.Pages.Livros;

[Authorize(Roles = "Admin")]
public class ExemplaresModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ExemplaresModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty(SupportsGet = true)]
    public int LivroID { get; set; }

    public Livro? Livro { get; private set; }

    public List<Exemplar> Exemplares { get; private set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    [TempData]
    public string? Erro { get; set; }

    private async Task<HttpClient?> CriarClientAutenticado()
    {
        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return null;

        var client = _httpClientFactory.CreateClient("BibliotecaAPI");

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return client;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (LivroID <= 0)
            return BadRequest();

        var client = await CriarClientAutenticado();

        if (client == null)
            return Challenge();

        try
        {
            var respostaLivro = await client.GetAsync($"api/Livros/{LivroID}");

            if (respostaLivro.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (!respostaLivro.IsSuccessStatusCode)
            {
                Erro = "Não foi possível consultar o livro.";
                return Page();
            }

            Livro = await respostaLivro.Content.ReadFromJsonAsync<Livro>();

            var respostaExemplares = await client.GetAsync(
                $"api/Livros/{LivroID}/Exemplares");

            if (!respostaExemplares.IsSuccessStatusCode)
            {
                Erro = "Não foi possível carregar os exemplares.";
                return Page();
            }

            Exemplares = await respostaExemplares.Content
                .ReadFromJsonAsync<List<Exemplar>>() ?? new();
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível conectar à API.";
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAdicionarAsync()
    {
        var client = await CriarClientAutenticado();

        if(LivroID <= 0)
        {
            return BadRequest("ID do livro inválido");
        }

        if (client == null)
            return Challenge();

        try
        {
            var resposta = await client.PostAsync(
                $"api/Livros/{LivroID}/Exemplares",
                null);

            if (resposta.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (resposta.StatusCode == HttpStatusCode.Created)
            {
                Mensagem = "Exemplar adicionado com sucesso!";
            }
            else
            {
                Erro = "Não foi possível adicionar o exemplar.";
            }
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível conectar à API.";
        }

        return RedirectToPage(new { livroID = LivroID });
    }
}
