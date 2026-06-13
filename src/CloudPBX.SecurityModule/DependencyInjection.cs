using CloudPBX.Application.Interfaces;
using CloudPBX.SecurityModule.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.SecurityModule;

public static class DependencyInjection
{
    public static IServiceCollection AddSecurityModule(this IServiceCollection services)
    {
        services.AddScoped<ISecurityService, SecurityService>();
        return services;
    }
}
