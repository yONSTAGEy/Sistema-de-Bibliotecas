using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaBiblioteca.Web.Models;

namespace SistemaBiblioteca.Web.Pages.Conta;

public class LoginModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Informe o seu e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Informe sua senha.")]
    public string Senha { get; set; } = string.Empty;

    private readonly IHttpClientFactory _httpClientFactory;

    public LoginModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var client = _httpClientFactory.CreateClient("BibliotecaAPI");

        var resposta = await client.PostAsJsonAsync("api/autenticacao/login", new { Email, Senha });

        if (!resposta.IsSuccessStatusCode)
        {
            var erro = await resposta.Content.ReadFromJsonAsync<ApiErrorResponse>();

            ModelState.AddModelError(string.Empty, erro?.Mensagem ?? "Não foi possivel realizar o login. Tente novamente mais tarde.");

            return Page();
        }

        var resultado = await resposta.Content.ReadFromJsonAsync<LoginResponse>();

        if (resultado is null || string.IsNullOrWhiteSpace(resultado.Token))
        {
            ModelState.AddModelError(string.Empty, "Não foi possivel realizar o login. Tente novamente mais tarde.");
            return Page();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, resultado.Usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, resultado.Usuario.Nome),
            new Claim(ClaimTypes.Email, resultado.Usuario.Email ?? "")
        };

        foreach (var papel in resultado.Usuario.Papeis)
        {
            claims.Add(new Claim(ClaimTypes.Role, papel));
        }

        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identidade);

        var propriedades = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = resultado.Expiracao.ToUniversalTime()
        };

        propriedades.StoreTokens(new[]
        {
            new AuthenticationToken
            {
                Name = "access_token",
                Value = resultado.Token
            }
        });

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, propriedades);

        var ehAdmin = resultado.Usuario.Papeis.Contains("Admin");

        Console.WriteLine("======== DIAGNÓSTICO DE LOGIN ========");
        Console.WriteLine($"Nome: {resultado.Usuario.Nome}");
        Console.WriteLine($"Papéis recebidos: {string.Join(", ", resultado.Usuario.Papeis)}");
        Console.WriteLine($"É admin: {ehAdmin}");
        Console.WriteLine("======================================");

        if (ehAdmin)
        {
            return RedirectToPage("/Index");
        }
        return RedirectToPage("/MeusEmprestimos");

    }
}
