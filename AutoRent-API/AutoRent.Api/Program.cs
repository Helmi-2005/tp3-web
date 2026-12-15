using System.Text.Json.Serialization;
using AutoRent.Api.Data;
using AutoRent.Api.Infrastructure;
using AutoRent.Api.Repositories;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =======================================================================
// 1. CONTRÔLEURS + JSON : IgnoreCycles protège contre les boucles infinies
//    Voiture -> CategoryVoiture -> Voitures -> Voiture ... lors de la sérialisation
// =======================================================================
builder.Services.AddControllers(options =>
    {
        // Routes en minuscules : /api/categories plutôt que /api/Categories
        options.Conventions.Add(new RouteTokenTransformerConvention(new LowercaseParameterTransformer()));
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Réponses d'erreur normalisées au format « problem details » (RFC 7807), y compris pour les 500
builder.Services.AddProblemDetails();

// =======================================================================
// 2. SWAGGER (documentation OpenAPI + interface de test sur /swagger)
// =======================================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =======================================================================
// 3. DBCONTEXT EF CORE (SQL SERVER LOCALDB)
// =======================================================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("La chaîne de connexion 'DefaultConnection' est absente de appsettings.json.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// =======================================================================
// 4. REPOSITORIES (cycle Scoped : une instance par requête HTTP)
// =======================================================================
builder.Services.AddScoped<ICategoryVoitureRepository, CategoryVoitureRepository>();
builder.Services.AddScoped<IVoitureRepository, VoitureRepository>();

var app = builder.Build();

// Données de démonstration (optionnel) : "Seed": { "DemoData": true } dans appsettings.json
if (app.Configuration.GetValue<bool>("Seed:DemoData"))
{
    using var scope = app.Services.CreateScope();
    DbSeeder.Seed(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Interface web accessible sur /swagger

    // Confort : la racine du site redirige vers Swagger (non documenté dans Swagger lui-même)
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}
else
{
    app.UseExceptionHandler(); // exception non interceptée -> 500 au format problem details
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
