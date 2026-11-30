using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Services;
using Pharmaplast.Application.Validations;

namespace Pharmaplast.Application
{
    public static class ApplicationServiceRegistration
    {
        /// <summary>EVERY new service is registered here (one line) - not in Program.cs.</summary>
        public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICatalogService, CatalogService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IMediaService, MediaService>();
            services.AddScoped<IInquiryService, InquiryService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IContentService, ContentService>();
            services.AddScoped<IPostService, PostService>();

            // Registers every AbstractValidator<T> in this assembly
            services.AddValidatorsFromAssembly(typeof(LoginRequestValidator).Assembly);

            return services;
        }
    }
}
