using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Domain.Constants;
using Pharmaplast.Domain.Helper;
using Pharmaplast.Domain.IRepository;

namespace Pharmaplast.Infrastructure.Persistence.Repositories
{
    public class BaseRepository<T, DT> : IBaseRepository<T, DT> where T : class
    {
        protected readonly AppDbContext _context;

        public BaseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<T?> GetByIdAsync(DT id) => await _context.Set<T>().FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _context.Set<T>().ToListAsync();

        public async Task<T?> FindAsync(Expression<Func<T, bool>> criteria, string[]? includes = null)
            => await ApplyIncludes(_context.Set<T>(), includes).FirstOrDefaultAsync(criteria);

        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, string[]? includes = null)
            => await ApplyIncludes(_context.Set<T>(), includes).Where(criteria).ToListAsync();

        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int? skip, int? take,
            string[]? includes = null, Expression<Func<T, object>>? orderBy = null,
            string orderByDirection = ApplicationConstants.OrderByAscending)
        {
            var query = ApplyIncludes(_context.Set<T>(), includes).Where(criteria);
            query = ApplyOrder(query, orderBy, orderByDirection);   // order BEFORE skip/take

            if (skip.HasValue) query = query.Skip(skip.Value);
            if (take.HasValue) query = query.Take(take.Value);

            return await query.ToListAsync();
        }

        public IQueryable<T> FindAllQueryable(Expression<Func<T, bool>> criteria, string[]? includes = null)
            => ApplyIncludes(_context.Set<T>(), includes).Where(criteria);

        public IQueryable<T> GetAsQueryable() => _context.Set<T>().AsQueryable();

        public async Task<PagedList<T>> FindAllPagingAsync(Expression<Func<T, bool>> criteria, int? currentPage,
            int? itemsPerPage, string[]? includes = null, Expression<Func<T, object>>? orderBy = null,
            string orderByDirection = ApplicationConstants.OrderByAscending)
        {
            var query = ApplyIncludes(_context.Set<T>(), includes).Where(criteria);
            query = ApplyOrder(query, orderBy, orderByDirection);
            return await PagedList<T>.CreateAsync(query, currentPage ?? 1, itemsPerPage ?? 100);
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            return entity;
        }

        public async Task AddRangeAsync(IEnumerable<T> entities) => await _context.Set<T>().AddRangeAsync(entities);

        public T Update(T entity)
        {
            _context.Set<T>().Update(entity);
            return entity;
        }

        public void UpdateRange(IEnumerable<T> entities) => _context.Set<T>().UpdateRange(entities);
        public void Delete(T entity) => _context.Set<T>().Remove(entity);
        public void DeleteRange(IEnumerable<T> entities) => _context.Set<T>().RemoveRange(entities);

        public async Task<int> CountAsync() => await _context.Set<T>().CountAsync();
        public async Task<int> CountAsync(Expression<Func<T, bool>> criteria) => await _context.Set<T>().CountAsync(criteria);
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => await _context.Set<T>().AnyAsync(predicate);

        // ── helpers ────────────────────────────────────────────────────────────────
        private static IQueryable<T> ApplyIncludes(IQueryable<T> query, string[]? includes)
        {
            if (includes == null) return query;
            foreach (var include in includes)
                query = query.Include(include);
            return query;
        }

        private static IQueryable<T> ApplyOrder(IQueryable<T> query, Expression<Func<T, object>>? orderBy, string direction)
        {
            if (orderBy == null) return query;
            return direction == ApplicationConstants.OrderByDescending
                ? query.OrderByDescending(orderBy)
                : query.OrderBy(orderBy);
        }
    }
}
