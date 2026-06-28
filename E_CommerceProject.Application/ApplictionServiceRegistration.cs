using E_CommerceProject.Application.Contracts;
using E_CommerceProject.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_CommerceProject.Application
{
    public static class ApplictionServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { }, typeof(ApplictionServiceRegistration).Assembly);

            services.AddScoped<IProductService, ProductService>();

            return services;
        }
    }
}
