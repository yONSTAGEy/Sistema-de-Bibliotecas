namespace SistemaBiblioteca.Web.Models;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;

    public DateTime Expiracao { get; set; }

    public UsuarioLoginResponse Usuario { get; set; } = new();
}

public class UsuarioLoginResponse
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Email { get; set; }

    public List<string> Papeis { get; set; } = new();
}
