
using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Service;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SistemaBiblioteca.Tests;

public class UsuarioServiceTests
{
    private SqliteConnection CriarConexao()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        return connection;
    }

    private AppDbContext CriarContexto(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }

    private Usuario CriarUsuario()
    {
        return new Usuario
        {
            Nome = "João Silva",
            CPF = "52998224725",
            Email = "joao@email.com",
            UserName = "joao@email.com"
        };
    }

    private Livro CriarLivro()
    {
        return new Livro
        {
            Titulo = "Dom Casmurro",
            Autores = new List<Autor>
            {
                new Autor { Nome = "Machado de Assis" }
            },
            Ano = 1899
        };
    }

    // Validação de CPF

    [Fact]
    public void DeveValidarCPFValido()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarCPF("52998224725");

        Assert.True(resultado);
    }

    [Fact]
    public void DeveValidarCPFFormatado()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarCPF("529.982.247-25");

        Assert.True(resultado);
    }

    [Fact]
    public void NaoDeveValidarCPFComDigitosRepetidos()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarCPF("11111111111");

        Assert.False(resultado);
    }

    [Fact]
    public void NaoDeveValidarCPFComQuantidadeIncorretaDeDigitos()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarCPF("123456789");

        Assert.False(resultado);
    }

    [Fact]
    public void NaoDeveValidarCPFComLetras()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarCPF("529982247AB");

        Assert.False(resultado);
    }

    // Validação de e-mail

    [Fact]
    public void DeveValidarEmailCorreto()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarEmail("usuario@email.com");

        Assert.True(resultado);
    }

    [Fact]
    public void NaoDeveValidarEmailIncorreto()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarEmail("usuario@email");

        Assert.False(resultado);
    }

    [Fact]
    public void NaoDeveValidarEmailVazio()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarEmail("");

        Assert.False(resultado);
    }

    [Fact]
    public void NaoDeveValidarEmailNulo()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.ValidarEmail(null);

        Assert.False(resultado);
    }

    // Busca por ID

    [Fact]
    public void DeveBuscarUsuarioPorId()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var usuario = CriarUsuario();

        context.Usuario.Add(usuario);
        context.SaveChanges();

        var resultado = service.BuscarPorId(usuario.Id);

        Assert.NotNull(resultado);
        Assert.Equal("João Silva", resultado.Nome);
    }

    [Fact]
    public void DeveRetornarNullQuandoUsuarioNaoForEncontrado()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.BuscarPorId(999);

        Assert.Null(resultado);
    }

    // Busca por nome

    [Fact]
    public void DeveBuscarUsuarioPorNome()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        context.Usuario.Add(CriarUsuario());
        context.SaveChanges();

        var resultado = service.BuscarPorNome("João");

        Assert.Single(resultado);
        Assert.Equal("João Silva", resultado[0].Nome);
    }

    [Fact]
    public void DeveBuscarNomeSemDiferenciarMaiusculasEMinusculas()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        context.Usuario.Add(CriarUsuario());
        context.SaveChanges();

        var resultado = service.BuscarPorNome("JOÃO");

        Assert.Single(resultado);
    }

    [Fact]
    public void DeveRetornarListaVaziaQuandoNomeNaoForEncontrado()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        context.Usuario.Add(CriarUsuario());
        context.SaveChanges();

        var resultado = service.BuscarPorNome("Maria");

        Assert.Empty(resultado);
    }

    // Atualização

    [Fact]
    public void DeveAtualizarUsuario()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var usuario = CriarUsuario();

        context.Usuario.Add(usuario);
        context.SaveChanges();

        var usuarioAtualizado = new Usuario
        {
            Id = usuario.Id,
            Nome = "João Atualizado",
            CPF = "11144477735"
        };

        var resultado = service.Update(usuarioAtualizado);

        Assert.True(resultado);
        Assert.Equal("João Atualizado",
            context.Usuario.Find(usuario.Id)!.Nome);
        Assert.Equal("11144477735",
            context.Usuario.Find(usuario.Id)!.CPF);
    }

    [Fact]
    public void NaoDeveAtualizarUsuarioInexistente()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var usuario = new Usuario
        {
            Id = 999,
            Nome = "Usuario inexistente",
            CPF = "52998224725"
        };

        var resultado = service.Update(usuario);

        Assert.False(resultado);
    }

    // Remoção

    [Fact]
    public void DeveRemoverUsuarioSemEmprestimos()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var usuario = CriarUsuario();

        context.Usuario.Add(usuario);
        context.SaveChanges();

        var resultado = service.RemoverUsuario(usuario.Id);

        Assert.True(resultado);
        Assert.Null(context.Usuario.Find(usuario.Id));
    }

    [Fact]
    public void NaoDeveRemoverUsuarioComEmprestimoAtivo()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var usuario = CriarUsuario();
        var livro = CriarLivro();

        context.Usuario.Add(usuario);
        context.Livros.Add(livro);
        context.SaveChanges();

        context.Emprestimo.Add(new Emprestimo
        {
            UsuarioID = usuario.Id,
            LivroID = livro.ID,
            Usuario = usuario,
            Livros = livro,
            DataEmprestimo = DateTime.Today,
            DataDevolucaoPrevista = DateTime.Today.AddDays(7)
        });

        context.SaveChanges();

        var resultado = service.RemoverUsuario(usuario.Id);

        Assert.False(resultado);
        Assert.NotNull(context.Usuario.Find(usuario.Id));
    }

    [Fact]
    public void NaoDeveRemoverUsuarioComEmprestimoDevolvido()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var usuario = CriarUsuario();
        var livro = CriarLivro();

        context.Usuario.Add(usuario);
        context.Livros.Add(livro);
        context.SaveChanges();

        context.Emprestimo.Add(new Emprestimo
        {
            UsuarioID = usuario.Id,
            LivroID = livro.ID,
            Usuario = usuario,
            Livros = livro,
            DataEmprestimo = DateTime.Today.AddDays(-10),
            DataDevolucaoPrevista = DateTime.Today.AddDays(-3),
            DataDevolucaoReal = DateTime.Today
        });

        context.SaveChanges();

        var resultado = service.RemoverUsuario(usuario.Id);

        Assert.False(resultado);
        Assert.NotNull(context.Usuario.Find(usuario.Id));
    }

    [Fact]
    public void NaoDeveRemoverUsuarioInexistente()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new UsuarioService(context);

        var resultado = service.RemoverUsuario(999);

        Assert.False(resultado);
    }
}
