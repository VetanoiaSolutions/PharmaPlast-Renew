using Microsoft.EntityFrameworkCore;

namespace Pharmaplast.Domain.Helper
{
    public class PagedList<T> : List<T>
    {
        public PagedList(IEnumerable<T> items, int pageNumber, int count, int pageSize, int startFrom, int endTo)
        {
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            PageSize = pageSize;
            TotalCount = count;
            StartFrom = startFrom;
            EndTo = endTo;
            AddRange(items);
        }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int StartFrom { get; set; }
        public int EndTo { get; set; }

        public static async Task<PagedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Max(pageSize, 1);

            var count = await source.CountAsync();
            var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            var startFrom = items.Count == 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
            var endTo = items.Count == 0 ? 0 : startFrom + items.Count - 1;
            return new PagedList<T>(items, pageNumber, count, pageSize, startFrom, endTo);
        }
    }
}
