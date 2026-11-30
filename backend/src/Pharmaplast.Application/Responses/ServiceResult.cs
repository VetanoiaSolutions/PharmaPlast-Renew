namespace Pharmaplast.Application.Responses
{
    /// <summary>Lets the API layer handle every result type uniformly.</summary>
    public interface IServiceResult
    {
        bool IsSuccess { get; }
    }

    /// <summary>
    /// Every service method returns this. Controllers turn IsSuccess into 200 / 400.
    /// Expected failures (not found, rule violated) => Fail(...). Never throw for those.
    /// </summary>
    public class ServiceResult<T> : IServiceResult
    {
        public bool IsSuccess { get; set; } = true;
        public T? Data { get; set; }
        public List<string> ErrorMessages { get; set; } = new();

        public static ServiceResult<T> Success(T data) => new() { IsSuccess = true, Data = data };

        public static ServiceResult<T> Fail(params string[] errors)
            => new() { IsSuccess = false, ErrorMessages = errors.ToList() };

        public static ServiceResult<T> Fail(IEnumerable<string> errors)
            => new() { IsSuccess = false, ErrorMessages = errors.ToList() };
    }
}
