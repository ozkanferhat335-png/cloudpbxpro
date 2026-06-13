using CloudPBX.Application.Interfaces;
using CloudPBX.Application.Services;
using CloudPBX.Domain.Interfaces;
using CloudPBX.Infrastructure.Data;
using CloudPBX.Infrastructure.Repositories;
using CloudPBX.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CloudPBX.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var usePostgres = configuration.GetValue<bool>("UsePostgres");

        if (usePostgres)
        {
            services.AddDbContext<CloudPbxDbContext>(options =>
                options.UseNpgsql(connectionString,
                    b => b.MigrationsAssembly("CloudPBX.Infrastructure")));
        }
        else
        {
            services.AddDbContext<CloudPbxDbContext>(options =>
                options.UseSqlite(connectionString ?? "Data Source=cloudpbx.db",
                    b => b.MigrationsAssembly("CloudPBX.Infrastructure")));
        }

        // Unit of Work & Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Infrastructure Services
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IActiveCalls, InMemoryActiveCalls>();
        services.AddScoped<IJwtService, JwtService>();

        // Application Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IExtensionService, ExtensionService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICallRecordService, CallRecordService>();
        services.AddScoped<IResellerService, ResellerService>();

        return services;
    }
}
