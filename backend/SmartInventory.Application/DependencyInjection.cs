using Microsoft.Extensions.DependencyInjection;

namespace SmartInventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(DependencyInjection).Assembly));
        
        // Register other application services here
        
        return services;
    }
}
