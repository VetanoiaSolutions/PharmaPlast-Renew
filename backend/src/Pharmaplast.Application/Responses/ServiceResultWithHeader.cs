namespace Pharmaplast.Application.Responses
{
    public class PaginationHeader
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int ItemsPerPage { get; set; }
        public int TotalItems { get; set; }
    }

    /// <summary>Same as ServiceResult but carries paging info (used by list endpoints).</summary>
    public class ServiceResultWithHeader<T> : IServiceResult
    {
        public bool IsSuccess { get; set; } = true;
        public T? Data { get; set; }
        public List<string> ErrorMessages { get; set; } = new();
        public PaginationHeader PaginationHeader { get; set; } = new();
    }
}
