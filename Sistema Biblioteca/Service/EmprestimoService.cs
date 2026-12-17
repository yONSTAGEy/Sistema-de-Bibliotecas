using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Service;

public class EmprestimoService
{
    private readonly AppDbContext _context;

    public EmprestimoService(AppDbContext context)
    {
        _context = context;
    }
    public Livro? BuscarLivro(int id)
    {
        return _context.Livros.Find(id);
    }

    public Exemplar? BuscarExemplar(int id)
    {
        return _context.Exemplares.Find(id);
    }

    public Usuario? BuscarUsuario(int id)
    {
        return _context.Usuario.Find(id);
    }

    public string Emprestimo(Emprestimo emprestimo)
    {
        if (!emprestimo.ExemplarID.HasValue)
        {
            return "Exemplar não informado";
        }
        var exemplar = BuscarExemplar(emprestimo.ExemplarID.Value);
        var BuscarUsuarioID = BuscarUsuario(emprestimo.UsuarioID);
        if (exemplar == null)
        {
            return "Exemplar não encontrado";
        }
        else if (BuscarUsuarioID == null)
        {
            return "Usuário não encontrado";
        }
        else if (_context.Emprestimo.Any(e => e.ExemplarID == exemplar.ID && e.DataDevolucaoReal == null))
        {
            return "Exemplar indisponível";
        }
        else
        {
            emprestimo.DataDevolucaoReal = null;
            emprestimo.LivroID = exemplar.LivroID;
            emprestimo.DataEmprestimo = DateTime.Today;
            emprestimo.DataDevolucaoPrevista = emprestimo.DataEmprestimo.AddDays(7);
            _context.Emprestimo.Add(emprestimo);

            try
            {
                _context.SaveChanges();
                return "Empréstimo feito";
            }
            catch (DbUpdateException)
            {
                _context.Entry(emprestimo).State = EntityState.Detached;

                if(_context.Emprestimo.Any(e => e.ExemplarID == exemplar.ID && e.DataDevolucaoReal == null))
                {
                    return "Exemplar indisponível";
                }
                throw;
            }
        }

    }

    public List<Emprestimo> ListarEmprestimo()
    {
        return _context.Emprestimo
        .Include(e => e.Exemplar)
        .ThenInclude(exemplar => exemplar!.Livro)
        .ThenInclude(livro => livro.Autores)
        .ToList();
    }

    public string DevolverEmprestimo(int emprestimoID, int usuarioID)
    {
        var emprestimo = _context.Emprestimo.Find(emprestimoID);
        if (emprestimo == null)
        {
            return "Empréstimo não encontrado";
        }
        if (emprestimo.UsuarioID != usuarioID)
        {
            return "Empréstimo não pertence ao usuário";
        }
        if (emprestimo.DataDevolucaoReal != null)
        {
            return "Livro já devolvido";
        }

        emprestimo.DataDevolucaoReal = DateTime.Now;
        _context.SaveChanges();
        return "Devolução realizada";
    }

    public List<Emprestimo> ListarEmprestimosUsuario(int usuarioID)
    {
        return _context.Emprestimo
        .Where(e => e.UsuarioID == usuarioID)
        .Include(e => e.Exemplar)
        .ThenInclude(exemplar => exemplar!.Livro)
        .ThenInclude(livro => livro.Autores)
        .ToList();
    }

    public List<Emprestimo> ListarEmprestimosAtrasadoAdmin()
    {
        var hoje = DateTime.Today;

        return _context.Emprestimo
        .Where(e => e.DataDevolucaoReal == null && e.DataDevolucaoPrevista < hoje)
        .Include(e => e.Exemplar)
        .ThenInclude(exemplar => exemplar!.Livro)
        .ThenInclude(livro => livro.Autores)
        .ToList();
    }


}
