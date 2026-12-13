using Microsoft.EntityFrameworkCore;
using Pupilo.Api.Data;
using Pupilo.Api.Hubs;
using Pupilo.Api.Models;
using Pupilo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<PupiloDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.Configure<DecayOptions>(builder.Configuration.GetSection("Decay"));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<PetStatsService>();
builder.Services.AddHostedService<StatsWorker>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader().AllowAnyMethod().AllowCredentials())); // credentials: needed by SignalR

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Pupilo API v1"));
}

// CORS goes first, otherwise the browser hides error bodies from the SPA.
app.UseCors();
// Every error response (unhandled exception, empty 4xx/5xx) is application/problem+json.
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHub<PetHub>("/hubs/pet");
app.Run();

public partial class Program;
