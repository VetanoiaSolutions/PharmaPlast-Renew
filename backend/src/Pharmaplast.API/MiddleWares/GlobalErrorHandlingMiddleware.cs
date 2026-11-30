using System.Net;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Domain.Exceptions;

namespace Pharmaplast.API.MiddleWares
{
    /// <summary>
    /// Last line of defence: maps UNEXPECTED exceptions (and NotFound/BadRequest exceptions) to ProblemDetails.
    /// Expected business failures should NOT throw - they return ServiceResult.Fail(...).
    /// </summary>
    public class GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger, IHostEnvironment env)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            if (context.Response.HasStarted) throw ex;

            var statusCode = ex switch
            {
                NotFoundException => (int)HttpStatusCode.NotFound,
                BadRequestException => (int)HttpStatusCode.BadRequest,
                _ => (int)HttpStatusCode.InternalServerError
            };

            // Never leak internals (stack traces, SQL, connection strings) from a 500 in production
            var detail = statusCode == 500 && !env.IsDevelopment() ? "An unexpected error occurred." : ex.Message;

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = statusCode,
                Title = statusCode switch { 400 => "Bad Request", 404 => "Not Found", _ => "Internal Server Error" },
                Detail = detail,
                Instance = context.Request.Path
            });
        }
    }
}
