using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using NorthWind.Application.Authorization;
using NorthWind.Application.Interfaces.Services;
using NorthWind.Application.Services;
using NorthWind.Application.Validators;

namespace NorthWind.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<PermissionPolicy>();
        services.AddValidatorsFromAssemblyContaining<CreateCustomerValidator>();

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        return services;
    }
}
