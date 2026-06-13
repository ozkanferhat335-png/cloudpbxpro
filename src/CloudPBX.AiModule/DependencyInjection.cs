using CloudPBX.AiModule.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.AiModule;

public static class DependencyInjection
{
    public static IServiceCollection AddAiModule(this IServiceCollection services, IConfiguration configuration)
    {
        var options = new AiOptions();
        configuration.GetSection(AiOptions.SectionName).Bind(options);
        services.AddSingleton(options);
        services.AddScoped<AiService>();
        return services;
    }
}
