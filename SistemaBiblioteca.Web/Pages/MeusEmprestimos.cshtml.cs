using Biblioteca.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SistemaBiblioteca.Web.Pages;

public class MeusEmprestimosModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MeusEmprestimosModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public List<Emprestimo> Emprestimos { get; private set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    [TempData]
    public string? Erro { get; set; }

    private async Task<HttpClient?> CriarClienteAutenticadoAsync()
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
        var client = await CriarClienteAutenticadoAsync();

        if (client == null)
            return Challenge();

        try
        {
            using var resposta = await client.GetAsync("api/Emprestimo/Meus%20empr%C3%A9stimos");

            if (resposta.StatusCode == HttpStatusCode.Unauthorized)
            {
                return Challenge();
            }
            if (resposta.StatusCode == HttpStatusCode.Forbidden)
            {
                return Forbid();
            }
            if (!resposta.IsSuccessStatusCode)
            {
                Erro = "Não foi possível carregar seus empréstimos";
                return Page();
            }

            Emprestimos = await resposta.Content.ReadFromJsonAsync<List<Emprestimo>>() ?? new();

            Emprestimos = Emprestimos
            .OrderByDescending(e => e.DataEmprestimo)
            .ToList();
        }
        catch (JsonException)
        {
            Erro = "Não foi possível interpretar os dados dos empréstimos.";
        }
        return Page();
    }

    public async Task<IActionResult> OnPostDevolverAsync(int emprestimoID)
    {
        if (emprestimoID <= 0)
        {
            return BadRequest();
        }

        var client = await CriarClienteAutenticadoAsync();

        if (client == null)
        {
            return Challenge();
        }

        try
        {
            using var resposta = await client.PutAsync(
                $"api/Emprestimo/Devolver/{emprestimoID}",
                null);

            if (resposta.StatusCode == HttpStatusCode.Unauthorized)
                return Challenge();

            if (resposta.StatusCode == HttpStatusCode.Forbidden)
                return Forbid();

            if (resposta.IsSuccessStatusCode)
            {
                Mensagem = "Devolução realizada com sucesso!";
            }
            else if (resposta.StatusCode == HttpStatusCode.NotFound)
            {
                Erro = "Empréstimo não encontrado.";
            }
            else
            {
                Erro = "Não foi possível realizar a devolução. Verifique se o empréstimo já foi devolvido.";
            }
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível conectar à API.";
        }

        return RedirectToPage();
    }
}
