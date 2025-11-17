using StarterApi.Api.Data;
using StarterApi.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add PostgreSQL database with Entity Framework Core
builder.AddNpgsqlDbContext<ApplicationDbContext>("starterdb");

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Apply migrations automatically in development
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Map default endpoints for health checks
app.MapDefaultEndpoints();

// Map controllers
app.MapControllers();

// Sample minimal API endpoints
app.MapGet("/api/items", async (ApplicationDbContext db) =>
{
    return await db.Items.ToListAsync();
})
.WithName("GetItems")
.WithOpenApi();

app.MapGet("/api/items/{id}", async (int id, ApplicationDbContext db) =>
{
    var item = await db.Items.FindAsync(id);
    return item is not null ? Results.Ok(item) : Results.NotFound();
})
.WithName("GetItem")
.WithOpenApi();

app.MapPost("/api/items", async (Item item, ApplicationDbContext db) =>
{
    db.Items.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/api/items/{item.Id}", item);
})
.WithName("CreateItem")
.WithOpenApi();

app.MapPut("/api/items/{id}", async (int id, Item item, ApplicationDbContext db) =>
{
    if (id != item.Id)
    {
        return Results.BadRequest();
    }

    db.Entry(item).State = EntityState.Modified;

    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!await db.Items.AnyAsync(e => e.Id == id))
        {
            return Results.NotFound();
        }
        throw;
    }

    return Results.NoContent();
})
.WithName("UpdateItem")
.WithOpenApi();

app.MapDelete("/api/items/{id}", async (int id, ApplicationDbContext db) =>
{
    var item = await db.Items.FindAsync(id);
    if (item is null)
    {
        return Results.NotFound();
    }

    db.Items.Remove(item);
    await db.SaveChangesAsync();

    return Results.NoContent();
})
.WithName("DeleteItem")
.WithOpenApi();

app.Run();
