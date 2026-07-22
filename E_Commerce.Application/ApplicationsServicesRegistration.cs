using E_Commerce.Application.Contracts;
using E_Commerce.Application.Profiles;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application
{
    public static class ApplicationsServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { } , typeof(ApplicationsServicesRegistration).Assembly);
            services.AddScoped<IProductServices, ProductService>();
            services.Configure<UrlSettings>(options => options.BaseUrl = "https://localhost:5001"); 
            return services;
        }
    }
}
