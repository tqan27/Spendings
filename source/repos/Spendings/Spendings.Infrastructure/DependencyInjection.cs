using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Spendings.Infrastructure.Persistence;
using Spendings.Infrastructure.Repositories;
using Spendings.Application.Interfaces;

namespace Spendings.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register the DbContext with the connection string from configuration
            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(configuration.GetConnectionString("DefaultConnection"), 
                    new MySqlServerVersion(new Version(8, 0, 0))));

            // Register repositories
            services.AddScoped<ISpendingsServices, SpendingsRepository>();

            return services;
        }
    }
}
