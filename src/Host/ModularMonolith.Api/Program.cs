using FastEndpoints.Swagger;
using ModularMonolith.Infrastructure.Rest.Extensions;
using ModularMonolith.Modules.Catalog;
using ModularMonolith.Modules.Identity;
using ModularMonolith.Modules.Orders;

var builder = WebApplication.CreateBuilder(args);

// 1. Register auto-configured endpoints with convention-based routing
builder.Services.AddAutoConfiguredFastEndpoints();

// 2. Endpoint discovery via source generator — each module assembly exposes a
//    compile-time DiscoveredTypes.All array, eliminating runtime assembly scanning.
builder.Services.AddSourceGeneratedEndpoints(
    typeof(ModularMonolith.Modules.Identity.DiscoveredTypes),
    typeof(ModularMonolith.Modules.Catalog.DiscoveredTypes),
    typeof(ModularMonolith.Modules.Orders.DiscoveredTypes));

// Swagger/OpenAPI documentation via NSwag
builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "ModularMonolith API";
        s.Version = "v1";
        s.Description = "Modular Monolith built with FastEndpoints and source generators.";
    };
    o.ShortSchemaNames = true;
});

// 2. Service registration via source generator — [RegisterService] attributes on service
//    classes cause the generator to emit RegisterServicesFrom{Assembly}() extension methods.
builder.Services
    .RegisterServicesFromModularMonolithModulesIdentity()
    .RegisterServicesFromModularMonolithModulesCatalog()
    .RegisterServicesFromModularMonolithModulesOrders();

var app = builder.Build();

// 3. Use FastEndpoints with reflection caching
app.UseFastEndpointsWithReflectionCache(cfg =>
{
    cfg.Binding.ReflectionCache
        .AddFromModularMonolithModulesIdentity()
        .AddFromModularMonolithModulesCatalog()
        .AddFromModularMonolithModulesOrders();
})
   .UseSwaggerGen();

app.Run();
