using System.Linq.Expressions;
using Ticketmaster.BuildingBlocks.Domain;

namespace Ticketmaster.BuildingBlocks.Repository
{
    public interface IRepository<T> where T : EntityBase
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<T?> FirstOrDefaultAsync(QueryOptions<T> options);
        Task<List<T>> ListAsync(QueryOptions<T> options);
        Task<int> CountAsync(QueryOptions<T> options);
        Task AddAsync(T obj);
        Task AddRangeAsync(List<T> objs);
        Task UpdateAsync(T obj);
        Task DeleteAsync(T obj);
        Task SoftDelete(T obj);
    }

    public sealed class QueryOptions<T> where T : EntityBase
    {
        public Expression<Func<T, bool>>? Predicate { get; init; }
        public Expression<Func<T, object>>[] Includes { get; init; } = [];
        public Func<IQueryable<T>, IOrderedQueryable<T>>? OrderBy { get; init; }
        public bool AsNoTracking { get; init; } = false;
        public bool IncludeDeleted { get; init; } = false;
        public int? Skip { get; init; }
        public int? Take { get; init; }
    }
}
