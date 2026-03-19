using ApiLabb;
using ApiLabb.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/alla-personer", async (AppDbContext context) =>
{
    var listan = context.Persons.ToList();
    return Results.Ok(listan);
});

app.MapGet("/person-intressen/{id}", async (int id, AppDbContext context) =>
{
    var personen = context.Persons
        .Include(p => p.Interests)
        .FirstOrDefault(p => p.PersonId == id);

    if (personen == null)
    {
        return Results.NotFound("Hittade ingen person med det IDt");
    }

    return Results.Ok(personen.Interests);
});

app.MapGet("/person-lankar/{id}", async (int id, AppDbContext context) =>
{
    var lankar = context.Links
        .Where(l => l.PersonId == id)
        .ToList();

    return Results.Ok(lankar);
});

app.MapPost("/koppla-person-intresse", async (int personId, int intresseId, AppDbContext context) =>
{
    var p = context.Persons.Include(x => x.Interests).FirstOrDefault(x => x.PersonId == personId);
    var i = context.Interests.FirstOrDefault(x => x.InterestId == intresseId);

    if (p != null && i != null)
    {
        p.Interests.Add(i);
        context.SaveChanges();
        return Results.Ok("gz det funka");
    }

    return Results.BadRequest("Kunde inte hitta personen eller intresset");
});

app.MapPost("/ny-lank", async (string url, int pId, int iId, AppDbContext context) =>
{
    var nyLank = new Link();
    nyLank.URL = url;
    nyLank.PersonId = pId;
    nyLank.InterestId = iId;

    context.Links.Add(nyLank);
    context.SaveChanges();

    return Results.Ok("Länken är sparad!");
});

app.Run();
