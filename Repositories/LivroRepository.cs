using Chapter.API.Data;
using Chapter.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.API.Repositories;

public class LivroRepository : ILivroRepository
{
    private readonly ChapterContext _context;

    public LivroRepository(ChapterContext context)
    {
        _context = context;
    }

    public async Task<List<Livro>> ListarAsync()
    {
        return await _context.Livros
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .ToListAsync();
    }

    public async Task<Livro?> BuscarAsync(int id)
    {
        return await _context.Livros.FindAsync(id);
    }

    public void Adicionar(Livro livro)
    {
        _context.Livros.Add(livro);
    }

    public void Excluir(Livro livro)
    {
        _context.Livros.Remove(livro);
    }

    public async Task<int> SalvarAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
