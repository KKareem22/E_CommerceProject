using E_CommerceProject.Domain.Contracts;

namespace E_CommerceProject.API.Extension
{
    public static class WebApplicationsExtension
    {
        public static async Task<WebApplication>SeedAndMigrateAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seed=scope.ServiceProvider.GetKeyedService<IDataSeeder>("Catalog");
            await seed.SeedDataAsync();
            return app;
        }
    }
}
