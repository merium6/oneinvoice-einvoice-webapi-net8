using Infrastructure.Identity.Services;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;


namespace Infrastructure.Extensions
{
    public static class InfrastructureServiceExtensions
    {
        public static void EnsureDatabaseSeeding(this IServiceProvider services)
        {
            using (var scope = services.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                try
                {
                    var context = scopedServices.GetRequiredService<EInvoiceDbContext>();
                    context.Database.EnsureCreated();

                    var seedDataService = scopedServices.GetRequiredService<ISeedDataService>();
                    seedDataService.SeedRolesAsync(scopedServices).Wait();
                    seedDataService.SeedSuperAdminUserAsync(scopedServices).Wait();
                }
                catch (Exception ex)
                {
                    var logger = scopedServices.GetRequiredService<ILogger<EInvoiceDbContext>>();
                    logger.LogError(ex, "An error occurred creating the DB.");
                }
            }
        }
    }
}
