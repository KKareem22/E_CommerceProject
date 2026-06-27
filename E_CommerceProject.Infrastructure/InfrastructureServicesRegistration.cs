using E_CommerceProject.Domain.Contracts;
using E_CommerceProject.Infrastructure.Data;
using E_CommerceProject.Infrastructure.DataSeeding;
using E_CommerceProject.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace E_CommerceProject.Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddInftastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
