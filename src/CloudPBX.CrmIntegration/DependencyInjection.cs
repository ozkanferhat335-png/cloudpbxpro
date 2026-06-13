using CloudPBX.Application.Interfaces;
using CloudPBX.CrmIntegration.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.CrmIntegration;

public static class DependencyInjection
{
    public static IServiceCollection AddCrmIntegration(this IServiceCollection services)
    {
        services.AddHttpClient("crm");
        services.AddScoped<ICrmService, CrmService>();
        return services;
    }
}
