using CloudPBX.QueueEngine.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.QueueEngine;

public static class DependencyInjection
{
    public static IServiceCollection AddQueueEngine(this IServiceCollection services)
    {
        services.AddSingleton<QueueManager>();
        return services;
    }
}
