using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NorthWind.Application.Interfaces;
using NorthWind.Infrastructure.Repositories;

namespace NorthWind.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("NorthWindConnection")
            ?? throw new InvalidOperationException("Connection string 'NorthWindConnection' is not configured.");

        services.AddSingleton<IDbConnectionFactory>(new SqlConnectionFactory(connectionString));
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
        services.AddScoped<IEmployeeTerritoryRepository, EmployeeTerritoryRepository>();
        services.AddScoped<ICustomerCustomerDemoRepository, CustomerCustomerDemoRepository>();

        return services;
    }
}
