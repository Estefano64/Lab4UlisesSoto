using Microsoft.EntityFrameworkCore;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;

namespace Lab4UlisesSoto.Repositories.Implementations
{
    public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
    {
        public CategoriaRepository(tiendadbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Categoria>> GetCategoriasConProductosAsync()
        {
            return await _dbSet
                .Include(c => c.Productos)
                .ToListAsync();
        }

        public async Task<Categoria?> GetCategoriaConProductosAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.CategoriaId == id);
        }
    }
}