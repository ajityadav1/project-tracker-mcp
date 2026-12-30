using Microsoft.EntityFrameworkCore;
using ProjectTracker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TrackerDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Tracker")));

var app = builder.Build();

// A real health check: is the database reachable?
app.MapGet("/health", async (TrackerDbContext db) =>
    await db.Database.CanConnectAsync() ? Results.Ok("healthy") : Results.Problem("database unreachable"));

// Temporary debug endpoint; we remove it on Day 2
app.MapGet("/debug/projects", async (TrackerDbContext db) =>
    await db.Projects.Select(p => new { p.Id, p.Name, TaskCount = p.Tasks.Count }).ToListAsync());

app.Run();