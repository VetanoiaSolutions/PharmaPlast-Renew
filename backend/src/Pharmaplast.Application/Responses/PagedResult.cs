using Pharmaplast.Domain.Helper;

namespace Pharmaplast.Application.Responses
{
    public static class PagedResult
    {
        /// <summary>Wraps a PagedList (already mapped to DTOs) in ServiceResultWithHeader.</summary>
        public static ServiceResultWithHeader<List<T>> From<T>(PagedList<T> page) => new()
        {
            IsSuccess = true,
            Data = page.ToList(),
            PaginationHeader = new PaginationHeader
            {
                CurrentPage = page.CurrentPage,
                TotalPages = page.TotalPages,
                ItemsPerPage = page.PageSize,
                TotalItems = page.TotalCount
            }
        };

        public static ServiceResultWithHeader<List<T>> Fail<T>(IEnumerable<string> errors)
            => new() { IsSuccess = false, ErrorMessages = errors.ToList() };
    }
}
