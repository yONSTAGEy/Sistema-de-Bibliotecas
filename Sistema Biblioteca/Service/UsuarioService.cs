using Biblioteca.Models;
using Biblioteca.Data;

using System.Text.RegularExpressions;
namespace Biblioteca.Service;

public class UsuarioService
{
    private readonly AppDbContext _context;

    public UsuarioService(AppDbContext context)
    {
        _context = context;
    }

    public bool ValidarEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        //Rever isso depois, codigo RegEx, valida se o email é valido, mas não valida se o dominio existe
        return Regex.IsMatch(email, @"^[^@]+@[^@. ]+\.[^@. ]+$"

        );
    }

    public bool ValidarCPF(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        string CPF = cpf.Replace(".", "").Replace("-", "");

        if (CPF.Length != 11 || !CPF.All(char.IsDigit))
            return false;

        if (CPF.All(c => c == CPF[0]))
            return false;

        int soma = 0;
        int primeiroDigito;

        for (int i = 0; i < 9; i++)
        {
            //Rever isto depois, o (CPF[i] - '0') é uma forma de converter o caractere em um número inteiro
            soma += (CPF[i] - '0') * (10 - i);
        }

        int resto = soma % 11;

        if (resto < 2)
        {
            primeiroDigito = 0;

        }
        else
        {
            primeiroDigito = 11 - resto;
        }

        if (primeiroDigito != (CPF[9] - '0'))
        {
            return false;
        }

        int somasegundo = 0;
        int segundoDigito;
        for (int i = 0; i < 10; i++)
        {
            somasegundo += (CPF[i] - '0') * (11 - i);
        }

        int restoSegundo = somasegundo % 11;

        if (restoSegundo < 2)
        {
            segundoDigito = 0;

        }
        else
        {
            segundoDigito = 11 - restoSegundo;
        }

        if (segundoDigito != (CPF[10] - '0'))
        {
            return false;
        }

        return true;
    }
    public Usuario? BuscarPorId(int id)
    {
        return _context.Usuario.Find(id);
    }

    public List<Usuario> BuscarPorNome(string nome)
    {
        return _context.Usuario
        .Where(u => u.Nome.ToLower().Contains(nome.ToLower()))
        .ToList();
    }

    public bool Update(Usuario usuario)

    {
        var UsuarioExistente = BuscarPorId(usuario.Id);
        if (UsuarioExistente == null)
            return false;

        UsuarioExistente.Nome = usuario.Nome;
        UsuarioExistente.CPF = usuario.CPF;

        _context.SaveChanges();

        return true;

    }

    public bool RemoverUsuario(int id)
    {
        var buscaUsuario = BuscarPorId(id);
        if (_context.Emprestimo.Any(e => e.UsuarioID == id))
        {
            return false;
        }
        if (buscaUsuario != null)
        {
            _context.Usuario.Remove(buscaUsuario);
            _context.SaveChanges();
            return true;
        }
        return false;

    }
}
