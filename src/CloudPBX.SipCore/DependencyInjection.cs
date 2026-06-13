using CloudPBX.SipCore.Configuration;
using CloudPBX.SipCore.Interfaces;
using CloudPBX.SipCore.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.SipCore;

public static class DependencyInjection
{
    public static IServiceCollection AddSipCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SipServerOptions>(configuration.GetSection(SipServerOptions.SectionName));

        services.AddSingleton<IRtpManager, RtpManager>();
        services.AddScoped<ISipRegistrar, SipRegistrar>();
        services.AddScoped<ISipProxy, SipProxy>();
        services.AddSingleton<SipServer>();
        services.AddHostedService(sp => sp.GetRequiredService<SipServer>());

        return services;
    }
}
