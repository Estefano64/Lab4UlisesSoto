using Lab4UlisesSoto.Models;

namespace Lab4UlisesSoto.Repositories.Interfaces
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        Task<Cliente?> GetByEmailAsync(string email);
        Task<IEnumerable<Cliente>> GetClientesConOrdenesAsync();
        Task<bool> EmailExistsAsync(string email);
    }
}