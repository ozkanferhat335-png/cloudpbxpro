using CloudPBX.Application.Interfaces;
using CloudPBX.BillingEngine.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.BillingEngine;

public static class DependencyInjection
{
    public static IServiceCollection AddBillingEngine(this IServiceCollection services)
    {
        services.AddScoped<IBillingService, BillingService>();
        return services;
    }
}
