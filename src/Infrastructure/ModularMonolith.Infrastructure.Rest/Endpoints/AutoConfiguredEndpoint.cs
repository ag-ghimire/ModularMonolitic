using FastEndpoints;

namespace ModularMonolith.Infrastructure.Rest.Endpoints;

/// <summary>
/// Convention-based REST endpoint configuration.
/// Automatically determines HTTP method and route from class/request names.
/// Reduces boilerplate in endpoint implementations across modules.
/// </summary>
public abstract class AutoConfiguredEndpoint<TRequest, TResponse> : Endpoint<TRequest, TResponse>
    where TRequest : class, new()
    where TResponse : class, new()
{
    /// <summary>Override to customize module name (defaults to namespace extraction).</summary>
    protected virtual string Module => ExtractModuleName();

    /// <summary>Override to customize entity name (defaults to class name extraction).</summary>
    protected virtual string Entity => ExtractEntityName();

    /// <summary>Override to customize route prefix.</summary>
    protected virtual string RoutePrefix => $"/api/{Module.ToLower()}";

    public sealed override void Configure()
    {
        var method = InferHttpMethod();
        var route = BuildRoute(method);

        // Configure HTTP method
        switch (method)
        {
            case HttpVerb.Get:
                Get(route);
                break;
            case HttpVerb.Post:
                Post(route);
                break;
            case HttpVerb.Put:
                Put(route);
                break;
            case HttpVerb.Patch:
                Patch(route);
                break;
            case HttpVerb.Delete:
                Delete(route);
                break;
        }

        AllowAnonymous();
        ConfigureSummary(method);
        ConfigureCustom(); // Allow derived classes to add additional configuration
    }

    /// <summary>Override to add custom endpoint configuration beyond auto-discovery.</summary>
    protected virtual void ConfigureCustom() { }

    /// <summary>Infers HTTP method from endpoint class name.</summary>
    protected virtual HttpVerb InferHttpMethod()
    {
        var className = GetType().Name;
        return className switch
        {
            var n when n.Contains("Get", StringComparison.OrdinalIgnoreCase) => HttpVerb.Get,
            var n when n.Contains("Create", StringComparison.OrdinalIgnoreCase) => HttpVerb.Post,
            var n when n.Contains("Update", StringComparison.OrdinalIgnoreCase) => HttpVerb.Put,
            var n when n.Contains("Patch", StringComparison.OrdinalIgnoreCase) => HttpVerb.Patch,
            var n when n.Contains("Delete", StringComparison.OrdinalIgnoreCase) => HttpVerb.Delete,
            _ => HttpVerb.Post // default
        };
    }

    /// <summary>Builds RESTful route based on HTTP method and entity name.</summary>
    protected virtual string BuildRoute(HttpVerb method)
    {
        var entity = Entity.ToLower();
        return method switch
        {
            HttpVerb.Get => $"{RoutePrefix}/{entity}/{{id}}",
            HttpVerb.Post => $"{RoutePrefix}/{entity}",
            HttpVerb.Put => $"{RoutePrefix}/{entity}/{{id}}",
            HttpVerb.Patch => $"{RoutePrefix}/{entity}/{{id}}",
            HttpVerb.Delete => $"{RoutePrefix}/{entity}/{{id}}",
            _ => $"{RoutePrefix}/{entity}"
        };
    }

    /// <summary>Configures Swagger summary based on inferred HTTP method.</summary>
    protected virtual void ConfigureSummary(HttpVerb method)
    {
        var action = method switch
        {
            HttpVerb.Get => "Get",
            HttpVerb.Post => "Create",
            HttpVerb.Put => "Update",
            HttpVerb.Patch => "Patch",
            HttpVerb.Delete => "Delete",
            _ => "Execute"
        };

        Summary(s =>
        {
            s.Summary = $"{action} {Entity}";
            s.Description = $"Performs a {method} operation on the {Entity} resource within the {Module} module.";
        });
    }

    private string ExtractModuleName()
    {
        // Extract module name from namespace: "ModularMonolith.Modules.Catalog.Features.GetProduct"
        // Returns: "Catalog"
        var ns = GetType().Namespace ?? string.Empty;
        var parts = ns.Split('.');
        return parts.Length > 2 ? parts[2] : "api";
    }

    private string ExtractEntityName()
    {
        // Extract entity name from class name: "GetProductEndpoint"
        // Returns: "Product"
        var className = GetType().Name;
        var withoutEndpoint = className.EndsWith("Endpoint")
            ? className[..^8]
            : className;

        // Remove HTTP verb prefix: "GetProduct" -> "Product"
        return withoutEndpoint switch
        {
            var n when n.StartsWith("Get") => n[3..],
            var n when n.StartsWith("Create") => n[6..],
            var n when n.StartsWith("Update") => n[6..],
            var n when n.StartsWith("Patch") => n[5..],
            var n when n.StartsWith("Delete") => n[6..],
            var n when n.StartsWith("List") => n[4..],
            _ => withoutEndpoint
        };
    }
}

/// <summary>
/// Convention-based REST endpoint for GET list operations without request body.
/// </summary>
public abstract class AutoConfiguredEndpointWithoutRequest<TResponse> : EndpointWithoutRequest<TResponse>
    where TResponse : class, new()
{
    /// <summary>Override to customize module name (defaults to namespace extraction).</summary>
    protected virtual string Module => ExtractModuleName();

    /// <summary>Override to customize entity name (defaults to class name extraction).</summary>
    protected virtual string Entity => ExtractEntityName();

    /// <summary>Override to customize route prefix.</summary>
    protected virtual string RoutePrefix => $"/api/{Module.ToLower()}";

    public sealed override void Configure()
    {
        var method = HttpVerb.Get; // Always GET for list operations
        var route = BuildRoute(method);

        Get(route);
        AllowAnonymous();
        ConfigureSummary(method);
        ConfigureCustom();
    }

    /// <summary>Override to add custom endpoint configuration beyond auto-discovery.</summary>
    protected virtual void ConfigureCustom() { }

    /// <summary>Builds RESTful list route based on entity name.</summary>
    protected virtual string BuildRoute(HttpVerb method)
    {
        var entity = Entity.ToLower();
        return $"{RoutePrefix}/{entity}";
    }

    /// <summary>Configures Swagger summary for list endpoint.</summary>
    protected virtual void ConfigureSummary(HttpVerb method)
    {
        Summary(s =>
        {
            s.Summary = $"List {Entity}";
            s.Description = $"Returns all {Entity} resources from the {Module} module.";
        });
    }

    private string ExtractModuleName()
    {
        var ns = GetType().Namespace ?? string.Empty;
        var parts = ns.Split('.');
        return parts.Length > 2 ? parts[2] : "api";
    }

    private string ExtractEntityName()
    {
        var className = GetType().Name;
        var withoutEndpoint = className.EndsWith("Endpoint")
            ? className[..^8]
            : className;

        return withoutEndpoint switch
        {
            var n when n.StartsWith("Get") => n[3..],
            var n when n.StartsWith("List") => n[4..],
            _ => withoutEndpoint
        };
    }
}

public enum HttpVerb { Get, Post, Put, Patch, Delete }
