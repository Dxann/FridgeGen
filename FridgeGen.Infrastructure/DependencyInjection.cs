using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Infrastructure.Auth.Commands.ResetPassword;
using FridgeGen.Infrastructure.Caching;
using FridgeGen.Infrastructure.Data;
using FridgeGen.Infrastructure.FileStorage;
using FridgeGen.Infrastructure.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Reflection;

namespace FridgeGen.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["ConnectionStrings:DefaultConnection"] ?? configuration["DATABASE_URL"] ?? "Host=localhost;Database=fridgegen;Username=postgres;Password=postgres";
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly("FridgeGen.Infrastructure")));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddMemoryCache();

        var redisConn = configuration["Redis:ConnectionString"] ?? configuration["REDIS_CONNECTION"] ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConn));
        services.AddSingleton<ICacheService, RedisCacheService>();

        // Register MediatR handlers from Infrastructure
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        return services;
    }
}
