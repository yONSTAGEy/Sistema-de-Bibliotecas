using Biblioteca.Models;
using Xunit;

namespace SistemaBiblioteca.Tests;

public class EmprestimoTestes{
    [Fact]
    public void CalcularMulta_DevolucaoNoPrazo_RetornaZero()
    {
        var emprestimo = new Emprestimo
        {
            DataDevolucaoPrevista = DateTime.Today,
            DataDevolucaoReal = DateTime.Today
        };

        Assert.Equal(0m, emprestimo.CalcularMulta());
    }

    [Fact]
    public void CalcularMulta_DevolucaoAtrasada_RetornaDoisReaisPorDia()
    {
        var emprestimo = new Emprestimo
        {
            DataDevolucaoPrevista = DateTime.Today.AddDays(-2),
            DataDevolucaoReal = DateTime.Today
        };

        Assert.Equal(4m, emprestimo.CalcularMulta());
    }

    [Fact]
    public void EstaAtrasado_EmprestimoVencidoERetido_RetornaTrue()
    {
        var emprestimo = new Emprestimo
        {
            DataDevolucaoPrevista = DateTime.Today.AddDays(-1),
            DataDevolucaoReal = null
        };

        Assert.True(emprestimo.EstaAtrasado());
    }

    [Fact]
    public void EstaAtrasado_VencimentoHoje_RetornaFalse()
    {
        var emprestimo = new Emprestimo
        {
            DataDevolucaoPrevista = DateTime.Today,
            DataDevolucaoReal = null
        };

        Assert.False(emprestimo.EstaAtrasado());
    }

    [Fact]
    public void EstaAtrasado_EmprestimoJaDevolvido_RetornaFalse()
    {
        var emprestimo = new Emprestimo
        {
            DataDevolucaoPrevista = DateTime.Today.AddDays(-5),
            DataDevolucaoReal = DateTime.Today
        };

        Assert.False(emprestimo.EstaAtrasado());
    }
}
