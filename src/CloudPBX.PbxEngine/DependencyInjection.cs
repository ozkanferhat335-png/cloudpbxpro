using CloudPBX.PbxEngine.Interfaces;
using CloudPBX.PbxEngine.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.PbxEngine;

public static class DependencyInjection
{
    public static IServiceCollection AddPbxEngine(this IServiceCollection services)
    {
        services.AddSingleton<IPbxCallManager, PbxCallManager>();
        services.AddScoped<IRingGroupEngine, RingGroupEngine>();
        services.AddScoped<PbxService>();
        return services;
    }
}
