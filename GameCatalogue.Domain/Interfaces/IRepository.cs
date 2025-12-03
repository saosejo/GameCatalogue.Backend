using GameCatalogue.Domain.Common;
using System.Linq.Expressions;

namespace GameCatalogue.Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<PaginatedList<T>> GetPaginatedAsync(
            int pageIndex,
            int pageSize,
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
        Task<T> UpdateAsync(T entity);
    }
}
