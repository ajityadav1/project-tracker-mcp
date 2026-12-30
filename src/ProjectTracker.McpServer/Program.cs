using Microsoft.EntityFrameworkCore;
using ProjectTracker.Core;
using ProjectTracker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TrackerDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Tracker")));
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", async (TrackerDbContext db) =>
    await db.Database.CanConnectAsync() ? Results.Ok("healthy") : Results.Problem("database unreachable"));

app.MapMcp("/mcp");

app.Run();