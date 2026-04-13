using Microsoft.Extensions.DependencyInjection;
using NTUU.KPI.Chat.Server.Application.Interfaces;
using NTUU.KPI.Chat.Server.Application.Services;

namespace NTUU.KPI.Chat.Server.Application.Extensions;

/// <summary>
/// Extension methods for registering application services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds application services to the service collection.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IChatService, ChatService>();

        return services;
    }
}
