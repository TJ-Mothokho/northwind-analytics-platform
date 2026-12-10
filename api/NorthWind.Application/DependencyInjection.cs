using Microsoft.Extensions.DependencyInjection;

namespace NorthWind.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application services (use cases, validators, mappings) are registered here as they are added.
        return services;
    }
}
