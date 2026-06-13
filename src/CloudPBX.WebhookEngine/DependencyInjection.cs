using CloudPBX.Application.Interfaces;
using CloudPBX.WebhookEngine.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.WebhookEngine;

public static class DependencyInjection
{
    public static IServiceCollection AddWebhookEngine(this IServiceCollection services)
    {
        services.AddHttpClient("webhook");
        services.AddScoped<IWebhookService, WebhookService>();
        return services;
    }
}
