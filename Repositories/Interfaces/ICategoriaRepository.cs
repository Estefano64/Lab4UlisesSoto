using Lab4UlisesSoto.Models;

namespace Lab4UlisesSoto.Repositories.Interfaces
{
    public interface ICategoriaRepository : IRepository<Categoria>
    {
        Task<IEnumerable<Categoria>> GetCategoriasConProductosAsync();
        Task<Categoria?> GetCategoriaConProductosAsync(int id);
    }
}