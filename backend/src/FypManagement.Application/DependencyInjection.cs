using Microsoft.Extensions.DependencyInjection;

namespace FypManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application use-case services and validators will be registered here starting in Phase 2.
        return services;
    }
}
