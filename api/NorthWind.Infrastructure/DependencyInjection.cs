using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NorthWind.Application.Interfaces;

namespace NorthWind.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("NorthWindConnection")
            ?? throw new InvalidOperationException("Connection string 'NorthWindConnection' is not configured.");

        services.AddSingleton<IDbConnectionFactory>(new SqlConnectionFactory(connectionString));
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));

        return services;
    }
}
