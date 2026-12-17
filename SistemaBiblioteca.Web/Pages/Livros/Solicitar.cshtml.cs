
using Biblioteca.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SistemaBiblioteca.Web.Pages.Livros;

public class SolicitarModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public SolicitarModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty(SupportsGet = true)]
    public int LivroID { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Titulo { get; set; }

    [BindProperty]
    public int? ExemplarID { get; set; }

    public List<Exemplar> Exemplares { get; set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    [TempData]
    public string? Erro { get; set; }

    private async Task<HttpClient?> CriarClientAutenticadoAsync()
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

        var client = await CriarClientAutenticadoAsync();

        if (client == null)
            return Challenge();

        try
        {
            using var resposta = await client.GetAsync(
                $"api/Livros/{LivroID}/Exemplares");

            if (resposta.StatusCode == HttpStatusCode.Unauthorized)
                return Challenge();

            if (resposta.StatusCode == HttpStatusCode.Forbidden)
                return Forbid();

            if (resposta.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (!resposta.IsSuccessStatusCode)
            {
                Erro = "Não foi possível carregar os exemplares.";
                return Page();
            }

            Exemplares = await resposta.Content
                .ReadFromJsonAsync<List<Exemplar>>() ?? new();
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível conectar à API.";
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSolicitarAsync()
    {
        if (LivroID <= 0 || !ExemplarID.HasValue || ExemplarID <= 0)
        {
            Erro = "Selecione um exemplar válido.";
            return RedirectToPage(new { livroID = LivroID, titulo = Titulo });
        }

        var client = await CriarClientAutenticadoAsync();

        if (client == null)
            return Challenge();

        try
        {
            using var resposta = await client.PostAsync(
                $"api/Emprestimo?exemplarID={ExemplarID.Value}",
                null);

            if (resposta.StatusCode == HttpStatusCode.OK)
            {
                Mensagem = "Empréstimo solicitado com sucesso!";
            }
            else if (resposta.StatusCode == HttpStatusCode.Conflict)
            {
                Erro = "Esse exemplar já está emprestado.";
            }
            else if (resposta.StatusCode == HttpStatusCode.NotFound)
            {
                Erro = "Exemplar não encontrado.";
            }
            else
            {
                Erro = "Não foi possível realizar o empréstimo.";
            }
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível conectar à API.";
        }

        return RedirectToPage(new { livroID = LivroID, titulo = Titulo });
    }
}
