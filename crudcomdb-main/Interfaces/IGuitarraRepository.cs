using crudcomdb.Models;

namespace crudcomdb.Interfaces
{
    public interface IGuitarraRepository
    {
        Task Atualizar(Guitarra guitarra);
        Task<Guitarra?> BuscarPorId(int id);
        Task Deletar(int id);
        Task<List<Guitarra>> Listar();
        Task Salvar(Guitarra guitarra);
    }
}