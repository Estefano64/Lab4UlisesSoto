namespace Lab4UlisesSoto.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Repositorios principales
        IClienteRepository Clientes { get; }
        IProductoRepository Productos { get; }
        ICategoriaRepository Categorias { get; }
        
        // Métodos de transacción
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}