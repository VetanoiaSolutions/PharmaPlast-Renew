using System.Linq.Expressions;
using Pharmaplast.Domain.Constants;
using Pharmaplast.Domain.Helper;

namespace Pharmaplast.Domain.IRepository
{
    /// <summary>Generic repository. T = entity, DT = primary key type (int, long, string...).</summary>
    public interface IBaseRepository<T, DT> where T : class
    {
        Task<T?> GetByIdAsync(DT id);
        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> FindAsync(Expression<Func<T, bool>> criteria, string[]? includes = null);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, string[]? includes = null);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int? skip, int? take,
            string[]? includes = null, Expression<Func<T, object>>? orderBy = null,
            string orderByDirection = ApplicationConstants.OrderByAscending);

        /// <summary>Filtered IQueryable (not executed) - use when you need Select/GroupBy/Join projections.</summary>
        IQueryable<T> FindAllQueryable(Expression<Func<T, bool>> criteria, string[]? includes = null);
        IQueryable<T> GetAsQueryable();

        Task<PagedList<T>> FindAllPagingAsync(Expression<Func<T, bool>> criteria, int? currentPage, int? itemsPerPage,
            string[]? includes = null, Expression<Func<T, object>>? orderBy = null,
            string orderByDirection = ApplicationConstants.OrderByAscending);

        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        T Update(T entity);
        void UpdateRange(IEnumerable<T> entities);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);

        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> criteria);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    }
}
