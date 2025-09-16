using Microsoft.EntityFrameworkCore.Storage;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;

namespace Lab4UlisesSoto.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly tiendadbContext _context;
        private IDbContextTransaction? _transaction;

        // Propiedades de repositorios
        public IClienteRepository Clientes { get; private set; }
        public IProductoRepository Productos { get; private set; }
        public ICategoriaRepository Categorias { get; private set; }

        public UnitOfWork(tiendadbContext context)
        {
            _context = context;
            
            // Inicializar todos los repositorios
            Clientes = new ClienteRepository(context);
            Productos = new ProductoRepository(context);
            Categorias = new CategoriaRepository(context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   