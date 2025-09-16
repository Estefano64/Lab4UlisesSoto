using Lab4UlisesSoto.Models;

namespace Lab4UlisesSoto.Repositories.Interfaces
{
    public interface IProductoRepository : IRepository<Producto>
    {
        Task<IEnumerable<Producto>> GetProductosPorCategoriaAsync(int categoriaId);
        Task<IEnumerable<Producto>> GetProductosConStockAsync();
        Task<IEnumerable<Producto>> GetProductosConCategoriaAsync();
    }
}