using FastEndpoints;
using FastEndpoints.Swagger;
using ModularMonolith.Modules.Catalog;
using ModularMonolith.Modules.Identity;
using ModularMonolith.Modules.Orders;

var builder = WebApplication.CreateBuilder(args);

// 1. Endpoint discovery via source generator — each module assembly exposes a
//    compile-time DiscoveredTypes.All array, eliminating runtime assembly scanning.
builder.Services.AddFastEndpoints(o =>
{
    o.SourceGeneratorDiscoveredTypes.AddRange(ModularMonolith.Modules.Identity.DiscoveredTypes.All);
    o.SourceGeneratorDiscoveredTypes.AddRange(ModularMonolith.Modules.Catalog.DiscoveredTypes.All);
    o.SourceGeneratorDiscoveredTypes.AddRange(ModularMonolith.Modules.Orders.DiscoveredTypes.All);
});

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

// 3. Reflection cache via source generator — avoids runtime expression compilation
//    by using pre-generated AddFrom{Assembly}() extension methods.
app.UseFastEndpoints(cfg =>
{
    cfg.Serializer.Options.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;

    cfg.Binding.ReflectionCache
        .AddFromModularMonolithModulesIdentity()
        .AddFromModularMonolithModulesCatalog()
        .AddFromModularMonolithModulesOrders();
})
   .UseSwaggerGen();

app.Run();
