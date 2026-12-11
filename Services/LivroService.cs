using Chapter.API.Models;
using Chapter.API.DTOs;
using Chapter.API.Repositories;

namespace Chapter.API.Services;

public class LivroService
{
    private readonly ILivroRepository _repository;

    public LivroService(ILivroRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Livro>> ListarAsync()
    {
        return _repository.ListarAsync();
    }

    public Task<Livro?> BuscarAsync(int id)
    {
        return _repository.BuscarAsync(id);
    }

    public async Task<Livro> CriarAsync(LivroDto dados)
    {
        var livro = new Livro
        {
            Titulo = dados.Titulo.Trim(),
            QuantidadePaginas = dados.QuantidadePaginas,
            Disponivel = dados.Disponivel
        };

        _repository.Adicionar(livro);
        await _repository.SalvarAsync();

        return livro;
    }

    public async Task<bool> AtualizarAsync(int id, LivroDto dados)
    {
        var livro = await _repository.BuscarAsync(id);

        if (livro is null)
            return false;

        livro.Titulo = dados.Titulo.Trim();
        livro.QuantidadePaginas = dados.QuantidadePaginas;
        livro.Disponivel = dados.Disponivel;

        await _repository.SalvarAsync();

        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var livro = await _repository.BuscarAsync(id);

        if (livro is null)
            return false;

        _repository.Excluir(livro);
        await _repository.SalvarAsync();

        return true;
    }
}
