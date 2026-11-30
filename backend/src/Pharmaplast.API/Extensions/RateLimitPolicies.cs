using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Pharmaplast.API.Extensions
{
    public static class RateLimitPolicies
    {
        public const string PublicForms = "public-forms";

        /// <summary>Public forms: 5 submissions per minute per IP. Login: 10 attempts per 5 minutes per IP.</summary>
        public static IServiceCollection AddPharmaplastRateLimits(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy(PublicForms, http => RateLimitPartition.GetFixedWindowLimiter(
                    http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) }));
                options.AddPolicy(Login, http => RateLimitPartition.GetFixedWindowLimiter(
                    http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
            });
            return services;
        }

        public const string Login = "login";
    }
}
