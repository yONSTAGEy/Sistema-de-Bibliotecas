
using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Service;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SistemaBiblioteca.Tests;

public class EmprestimoServiceTests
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

    private List<Autor> CriarAutores(string nome)
    {
        return new List<Autor>
        {
            new Autor { Nome = nome }
        };
    }

    private Livro CriarLivro()
    {
        return new Livro
        {
            Titulo = "Dom Casmurro",
            Autores = CriarAutores("Machado de Assis"),
            Ano = 1899
        };
    }

    private Exemplar CriarExemplar(AppDbContext context, Livro livro)
    {
        var exemplar = new Exemplar
        {
            LivroID = livro.ID,
        };

        context.Exemplares
            .Add(exemplar);
        context.SaveChanges();

        return exemplar;
    }

    private Usuario CriarUsuario(string nome, string email, string cpf)
    {
        return new Usuario
        {
            Nome = nome,
            Email = email,
            CPF = cpf
        };
    }

    [Fact]
    public void DeveBuscarLivroPorId()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();

        context.Livros.Add(livro);
        context.SaveChanges();

        var resultado = service.BuscarLivro(livro.ID);

        Assert.NotNull(resultado);
        Assert.Equal("Dom Casmurro", resultado.Titulo);
    }

    [Fact]
    public void DeveRetornarNullQuandoLivroNaoForEncontrado()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var resultado = service.BuscarLivro(999);

        Assert.Null(resultado);
    }

    [Fact]
    public void DeveBuscarUsuarioPorId()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Usuario.Add(usuario);
        context.SaveChanges();

        var resultado = service.BuscarUsuario(usuario.Id);

        Assert.NotNull(resultado);
        Assert.Equal("João Silva", resultado.Nome);
    }

    [Fact]
    public void DeveRetornarNullQuandoUsuarioNaoForEncontrado()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var resultado = service.BuscarUsuario(999);

        Assert.Null(resultado);
    }

    [Fact]
    public void DeveRealizarEmprestimo()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();
        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Livros.Add(livro);
        context.Usuario.Add(usuario);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var emprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario.Id,
            ExemplarID = exemplar.ID
        };

        var resultado = service.Emprestimo(emprestimo);

        Assert.Equal("Empréstimo feito", resultado);
        Assert.Single(context.Emprestimo);
    }

    [Fact]
    public void NaoDeveRealizarEmprestimoComExemplarInexistente()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Usuario.Add(usuario);
        context.SaveChanges();

        var emprestimo = new Emprestimo
        {
            ExemplarID = 999,
            UsuarioID = usuario.Id
        };

        var resultado = service.Emprestimo(emprestimo);

        Assert.Equal("Exemplar não encontrado", resultado);
        Assert.Empty(context.Emprestimo);
    }

    [Fact]
    public void NaoDeveRealizarEmprestimoComUsuarioInexistente()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();

        context.Livros.Add(livro);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var emprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = 999,
            ExemplarID = exemplar.ID
        };

        var resultado = service.Emprestimo(emprestimo);

        Assert.Equal("Usuário não encontrado", resultado);
        Assert.Empty(context.Emprestimo);
    }

    [Fact]
    public void NaoDeveEmprestarLivroQueJaEstaEmprestado()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();

        var usuario1 = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        var usuario2 = CriarUsuario(
            "Pedro Silva",
            "pedro@gmail.com",
            "12345678909"
        );

        context.Livros.Add(livro);
        context.Usuario.AddRange(usuario1, usuario2);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var primeiroEmprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario1.Id,
            ExemplarID = exemplar.ID
        };

        var primeiroResultado = service.Emprestimo(primeiroEmprestimo);

        var segundoEmprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario2.Id,
            ExemplarID = exemplar.ID
        };

        var segundoResultado = service.Emprestimo(segundoEmprestimo);

        Assert.Equal("Empréstimo feito", primeiroResultado);
        Assert.Equal("Exemplar indisponível", segundoResultado);
        Assert.Single(context.Emprestimo);
    }

    [Fact]
    public void DevePermitirNovoEmprestimoDepoisDaDevolucao()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();

        var usuario1 = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        var usuario2 = CriarUsuario(
            "Pedro Silva",
            "pedro@gmail.com",
            "12345678909"
        );

        context.Livros.Add(livro);
        context.Usuario.AddRange(usuario1, usuario2);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var primeiroEmprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario1.Id,
            ExemplarID = exemplar.ID
        };

        Assert.Equal(
            "Empréstimo feito",
            service.Emprestimo(primeiroEmprestimo)
        );

        var resultadoDevolucao = service.DevolverEmprestimo(
            primeiroEmprestimo.ID,
            usuario1.Id
        );

        Assert.Equal("Devolução realizada", resultadoDevolucao);

        var segundoEmprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario2.Id,
            ExemplarID = exemplar.ID
        };

        var resultado = service.Emprestimo(segundoEmprestimo);

        Assert.Equal("Empréstimo feito", resultado);
        Assert.Equal(2, context.Emprestimo.Count());
    }

    [Fact]
    public void DeveDefinirDataDoEmprestimoComoHoje()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();
        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Livros.Add(livro);
        context.Usuario.Add(usuario);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var emprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario.Id,
            ExemplarID = exemplar.ID
        };

        service.Emprestimo(emprestimo);

        Assert.Equal(DateTime.Today, emprestimo.DataEmprestimo);
    }

    [Fact]
    public void DeveDefinirDevolucaoPrevistaParaSeteDias()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();
        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Livros.Add(livro);
        context.Usuario.Add(usuario);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var emprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario.Id,
            ExemplarID = exemplar.ID
        };

        service.Emprestimo(emprestimo);

        Assert.Equal(
            emprestimo.DataEmprestimo.AddDays(7),
            emprestimo.DataDevolucaoPrevista
        );
    }

    [Fact]
    public void DeveDefinirDevolucaoRealComoNullAoRealizarEmprestimo()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();
        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Livros.Add(livro);
        context.Usuario.Add(usuario);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var emprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario.Id,
            ExemplarID = exemplar.ID,
            DataDevolucaoReal = DateTime.Now
        };

        service.Emprestimo(emprestimo);

        Assert.Null(emprestimo.DataDevolucaoReal);
    }

    [Fact]
    public void DeveListarEmprestimos()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();
        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Livros.Add(livro);
        context.Usuario.Add(usuario);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        context.Emprestimo.Add(new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario.Id,
            ExemplarID = exemplar.ID
        });

        context.SaveChanges();

        var resultado = service.ListarEmprestimo();

        Assert.Single(resultado);
    }

    [Fact]
    public void DeveRetornarListaVaziaQuandoNaoExistiremEmprestimos()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var resultado = service.ListarEmprestimo();

        Assert.Empty(resultado);
    }

    [Fact]
    public void DeveDevolverEmprestimo()
    {
        using var connection = CriarConexao();
        using var context = CriarContexto(connection);
        var service = new EmprestimoService(context);

        var livro = CriarLivro();
        var usuario = CriarUsuario(
            "João Silva",
            "joao@gmail.com",
            "52998224725"
        );

        context.Livros.Add(livro);
        context.Usuario.Add(usuario);
        context.SaveChanges();

        var exemplar = CriarExemplar(context, livro);

        var emprestimo = new Emprestimo
        {
            LivroID = livro.ID,
            UsuarioID = usuario.Id,
            ExemplarID = exemplar.ID
        };

        service.Emprestimo(emprestimo);

        var resultado = service.DevolverEmprestimo(
            emprestimo.ID,
            usuario.Id
        );

        Assert.Equal("Devolução realizada", resultado);
    }

    [Fact]
public void NaoDeveRealizarEmprestimoSemExemplarInformado()
{
    using var connection = CriarConexao();
    using var context = CriarContexto(connection);
    var service = new EmprestimoService(context);

    var emprestimo = new Emprestimo
    {
        UsuarioID = 1,
        ExemplarID = null
    };

    var resultado = service.Emprestimo(emprestimo);

    Assert.Equal("Exemplar não informado", resultado);
    Assert.Empty(context.Emprestimo);
}

[Fact]
public void NaoDeveDevolverEmprestimoInexistente()
{
    using var connection = CriarConexao();
    using var context = CriarContexto(connection);
    var service = new EmprestimoService(context);

    var resultado = service.DevolverEmprestimo(999, 1);

    Assert.Equal("Empréstimo não encontrado", resultado);
}

[Fact]
public void NaoDeveDevolverEmprestimoDeOutroUsuario()
{
    using var connection = CriarConexao();
    using var context = CriarContexto(connection);
    var service = new EmprestimoService(context);

    var livro = CriarLivro();

    var usuario1 = CriarUsuario("João", "joao@gmail.com", "52998224725");
    var usuario2 = CriarUsuario("Pedro", "pedro@gmail.com", "12345678909");

    context.Livros.Add(livro);
    context.Usuario.AddRange(usuario1, usuario2);
    context.SaveChanges();

    var exemplar = CriarExemplar(context, livro);

    var emprestimo = new Emprestimo
    {
        LivroID = livro.ID,
        UsuarioID = usuario1.Id,
        ExemplarID = exemplar.ID
    };

    service.Emprestimo(emprestimo);

    var resultado = service.DevolverEmprestimo(
        emprestimo.ID,
        usuario2.Id
    );

    Assert.Equal("Empréstimo não pertence ao usuário", resultado);
    Assert.Null(emprestimo.DataDevolucaoReal);
}

[Fact]
public void NaoDeveDevolverEmprestimoJaDevolvido()
{
    using var connection = CriarConexao();
    using var context = CriarContexto(connection);
    var service = new EmprestimoService(context);

    var livro = CriarLivro();
    var usuario = CriarUsuario("João", "joao@gmail.com", "52998224725");

    context.Livros.Add(livro);
    context.Usuario.Add(usuario);
    context.SaveChanges();

    var exemplar = CriarExemplar(context, livro);

    var emprestimo = new Emprestimo
    {
        LivroID = livro.ID,
        UsuarioID = usuario.Id,
        ExemplarID = exemplar.ID
    };

    service.Emprestimo(emprestimo);

    service.DevolverEmprestimo(emprestimo.ID, usuario.Id);

    var resultado = service.DevolverEmprestimo(
        emprestimo.ID,
        usuario.Id
    );

    Assert.Equal("Livro já devolvido", resultado);
}

[Fact]
public void DeveListarSomenteEmprestimosDoUsuario()
{
    using var connection = CriarConexao();
    using var context = CriarContexto(connection);
    var service = new EmprestimoService(context);

    var livro = CriarLivro();

    var usuario1 = CriarUsuario("João", "joao@gmail.com", "52998224725");
    var usuario2 = CriarUsuario("Pedro", "pedro@gmail.com", "12345678909");

    context.Livros.Add(livro);
    context.Usuario.AddRange(usuario1, usuario2);
    context.SaveChanges();

    var exemplar1 = CriarExemplar(context, livro);
    var exemplar2 = CriarExemplar(context, livro);

    service.Emprestimo(new Emprestimo
    {
        LivroID = livro.ID,
        UsuarioID = usuario1.Id,
        ExemplarID = exemplar1.ID
    });

    service.Emprestimo(new Emprestimo
    {
        LivroID = livro.ID,
        UsuarioID = usuario2.Id,
        ExemplarID = exemplar2.ID
    });

    var resultado = service.ListarEmprestimosUsuario(usuario1.Id);

    Assert.Single(resultado);
    Assert.All(resultado, e => Assert.Equal(usuario1.Id, e.UsuarioID));
}

[Fact]
public void DeveListarSomenteEmprestimosAtivosAtrasados()
{
    using var connection = CriarConexao();
    using var context = CriarContexto(connection);
    var service = new EmprestimoService(context);

    var livro = CriarLivro();
    var usuario = CriarUsuario("João", "joao@gmail.com", "52998224725");

    context.Livros.Add(livro);
    context.Usuario.Add(usuario);
    context.SaveChanges();

    var exemplar1 = CriarExemplar(context, livro);
    var exemplar2 = CriarExemplar(context, livro);
    var exemplar3 = CriarExemplar(context, livro);

    var emprestimoAtrasado = new Emprestimo
    {
        LivroID = livro.ID,
        UsuarioID = usuario.Id,
        ExemplarID = exemplar1.ID
    };

    var emprestimoNoPrazo = new Emprestimo
    {
        LivroID = livro.ID,
        UsuarioID = usuario.Id,
        ExemplarID = exemplar2.ID
    };

    var emprestimoDevolvido = new Emprestimo
    {
        LivroID = livro.ID,
        UsuarioID = usuario.Id,
        ExemplarID = exemplar3.ID
    };

    service.Emprestimo(emprestimoAtrasado);
    service.Emprestimo(emprestimoNoPrazo);
    service.Emprestimo(emprestimoDevolvido);

    emprestimoAtrasado.DataDevolucaoPrevista = DateTime.Today.AddDays(-3);

    emprestimoNoPrazo.DataDevolucaoPrevista = DateTime.Today.AddDays(3);

    emprestimoDevolvido.DataDevolucaoPrevista = DateTime.Today.AddDays(-5);
    emprestimoDevolvido.DataDevolucaoReal = DateTime.Now;

    context.SaveChanges();

    var resultado = service.ListarEmprestimosAtrasadoAdmin();

    Assert.Single(resultado);
    Assert.Equal(emprestimoAtrasado.ID, resultado[0].ID);
}


}
