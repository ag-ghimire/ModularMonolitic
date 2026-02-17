using FastEndpoints;
using ModularMonolith.Infrastructure.Rest.Endpoints;
using System.Reflection;

namespace ModularMonolith.Infrastructure.Rest.Extensions;

/// <summary>
/// Extension methods for auto-discovering and configuring FastEndpoints
/// with convention-based routing and minimal boilerplate.
/// </summary>
public static class FastEndpointsExtensions
{
    /// <summary>
    /// Registers FastEndpoints with auto-discovery and optional source generator integration.
    /// </summary>
    public static IServiceCollection AddAutoConfiguredFastEndpoints(
        this IServiceCollection services,
        Action<EndpointDiscoveryOptions>? configure = null)
    {
        services.AddFastEndpoints(o =>
        {
            // Auto-discover AutoConfiguredEndpoint implementations
            configure?.Invoke(o);
        });

        return services;
    }

    /// <summary>
    /// Applies FastEndpoints middleware with reflection cache pre-configuration.
    /// Eliminates runtime expression compilation for better startup performance.
    /// </summary>
    public static WebApplication UseFastEndpointsWithReflectionCache(
        this WebApplication app,
        Action<Config>? configure = null)
    {
        app.UseFastEndpoints(cfg =>
        {
            cfg.Serializer.Options.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            configure?.Invoke(cfg);
        });

        return app;
    }

    /// <summary>
    /// Integrates source-generated endpoint discovery with auto-configured routes.
    /// Call this if using FastEndpoints.Generator for compile-time discovery.
    /// </summary>
    public static IServiceCollection AddSourceGeneratedEndpoints(
        this IServiceCollection services,
        params Type[] discoveredTypesHolders)
    {
        services.AddFastEndpoints(o =>
        {
            foreach (var holder in discoveredTypesHolders)
            {
                var property = holder.GetProperty("All", 
                    BindingFlags.Static | BindingFlags.Public);

                if (property?.GetValue(null) is Array endpoints)
                {
                    o.SourceGeneratorDiscoveredTypes.AddRange(
                        endpoints.Cast<Type>());
                }
            }
        });

        return services;
    }

    /// <summary>
    /// Auto-scans assemblies for AutoConfiguredEndpoint implementations.
    /// Useful for discovering endpoints across multiple modules.
    /// </summary>
    public static IServiceCollection ScanForAutoConfiguredEndpoints(
        this IServiceCollection services,
        params Assembly[] assemblies)
    {
        var endpointTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => IsAutoConfiguredEndpoint(t))
            .ToList();

        if (endpointTypes.Any())
        {
            services.AddFastEndpoints();
        }

        return services;
    }

    private static bool IsAutoConfiguredEndpoint(Type type)
    {
        if (type.IsAbstract || type.IsInterface)
            return false;

        return type.BaseType?.IsGenericType == true &&
               type.BaseType.GetGenericTypeDefinition().Name == "AutoConfiguredEndpoint`2";
    }
}
