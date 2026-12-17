using QuerySenseApp.Middleware;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using QuerySenseApp.Data;
using QuerySenseApp.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<StageDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add Semantic Kernel LLM-Powered Agent Architecture
builder.Services.AddSemanticKernelAgent(builder.Configuration);

// One place that turns unhandled exceptions into JSON error responses
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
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
