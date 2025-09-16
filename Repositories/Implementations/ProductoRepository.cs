using Microsoft.EntityFrameworkCore;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;

namespace Lab4UlisesSoto.Repositories.Implementations
{
    public class ProductoRepository : Repository<Producto>, IProductoRepository
    {
        public ProductoRepository(tiendadbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Producto>> GetProductosPorCategoriaAsync(int categoriaId)
        {
            return await _dbSet
                .Include(p => p.Categoria)
                .Where(p => p.CategoriaId == categoriaId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>> GetProductosConStockAsync()
        {
            return await _dbSet
                .Include(p => p.Categoria)
                .Where(p => p.Stock > 0)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>> GetProductosConCategoriaAsync()
        {
            return await _dbSet
                .Include(p => p.Categoria)
                .ToListAsync();
        }
    }
}