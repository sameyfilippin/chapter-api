using Chapter.API.Models;

namespace Chapter.API.Repositories;

public interface ILivroRepository
{
    Task<List<Livro>> ListarAsync();
    Task<Livro?> BuscarAsync(int id);
    void Adicionar(Livro livro);
    void Excluir(Livro livro);
    Task<int> SalvarAsync();
}
