using Microsoft.EntityFrameworkCore.Storage;
using Ticketmaster.BuildingBlocks.Data;
using Ticketmaster.BuildingBlocks.Domain;

namespace Ticketmaster.BuildingBlocks.Repository
{
    public interface IUnitOfWork
    {
        IRepository<T> Repository<T>() where T : EntityBase;
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContextBase _context;
        private readonly Dictionary<Type, object> _repositories = new();
        private IDbContextTransaction? _transaction;

        public UnitOfWork(AppDbContextBase context)
        {
            _context = context;
        }

        public IRepository<T> Repository<T>() where T : EntityBase
        {
            var type = typeof(T);

            if (_repositories.TryGetValue(type, out var existing))
                return (IRepository<T>)existing;

            var repository = new Repository<T>(_context);
            _repositories[type] = repository;

            return repository;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction ??= await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();

                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }
}
