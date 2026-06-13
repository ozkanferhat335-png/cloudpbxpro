using CloudPBX.Application.Interfaces;
using CloudPBX.ReportingEngine.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.ReportingEngine;

public static class DependencyInjection
{
    public static IServiceCollection AddReportingEngine(this IServiceCollection services)
    {
        services.AddScoped<IReportingService, ReportingService>();
        return services;
    }
}
