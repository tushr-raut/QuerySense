using QuerySenseApp.Api.Middleware;
using QuerySenseApp.Application;
using QuerySenseApp.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Clean Architecture: each layer registers its own services.
// Dependencies point inward: Api -> Infrastructure -> Application -> Domain.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// One place that turns unhandled exceptions into JSON error responses
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Serve the React app (built into wwwroot) from the same origin as the API
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("{*path:nonfile}", "index.html");

app.Run();
