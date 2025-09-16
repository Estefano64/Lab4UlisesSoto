using Microsoft.EntityFrameworkCore;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;

namespace Lab4UlisesSoto.Repositories.Implementations
{
    public class ClienteRepository : Repository<Cliente>, IClienteRepository
    {
        public ClienteRepository(tiendadbContext context) : base(context)
        {
        }

        public async Task<Cliente?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Correo == email);
        }

        public async Task<IEnumerable<Cliente>> GetClientesConOrdenesAsync()
        {
            return await _dbSet
                .Include(c => c.Ordenes)
                .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(c => c.Correo == email);
        }
    }
}