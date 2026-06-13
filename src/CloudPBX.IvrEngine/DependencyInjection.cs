using CloudPBX.IvrEngine.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.IvrEngine;

public static class DependencyInjection
{
    public static IServiceCollection AddIvrEngine(this IServiceCollection services)
    {
        services.AddSingleton<ITtsService>(new TtsService("/var/tts"));
        services.AddScoped<IvrProcessor>();
        return services;
    }
}
