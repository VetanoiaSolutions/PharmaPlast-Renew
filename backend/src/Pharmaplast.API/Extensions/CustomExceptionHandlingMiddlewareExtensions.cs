using Pharmaplast.API.MiddleWares;

namespace Pharmaplast.API.Extensions
{
    public static class CustomExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomExceptionHandling(this IApplicationBuilder app)
            => app.UseMiddleware<GlobalErrorHandlingMiddleware>();
    }
}
