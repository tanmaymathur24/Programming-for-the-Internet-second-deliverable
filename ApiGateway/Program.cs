using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using MMLib.SwaggerForOcelot.DependencyInjection;
using MMLib.SwaggerForOcelot.Middleware;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Load configuration from ocelot.json and environment variables
builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

//  ocelot services for API gateway 
builder.Services.AddOcelot(builder.Configuration);

// swagger support for ocelot routes
builder.Services.AddSwaggerForOcelot(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aggregation",
        Version = "v1"
    });
});

builder.Services.AddControllers();

builder.Services.AddHttpClient();

var app = builder.Build();

app.UseSwagger();

// Configure Swagger UI endpoint
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Aggregation - v1");
    options.RoutePrefix = "gateway-swagger";
});


app.UseRouting();

app.UseAuthorization();

app.MapControllers();

// enable Swagger UI for Ocelot aggregated routes
await app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
})
.UseOcelot();

// Run the application
app.Run();