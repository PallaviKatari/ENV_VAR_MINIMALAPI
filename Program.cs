using DotNetEnv;
using ENV_VAR_MINIMALAPI.Data;
using ENV_VAR_MINIMALAPI.Models;
using Microsoft.EntityFrameworkCore;

// Load .env file
Env.Load();

// Read environment variables
string dbConnection = Env.GetString("DB_CONNECTION");
string secretKey = Env.GetString("SECRET_KEY");
bool featureFlag = Env.GetBool("FEATURE_FLAG");

Console.WriteLine($"DB_CONNECTION: {dbConnection}");
Console.WriteLine($"SECRET_KEY: {secretKey}");
Console.WriteLine($"FEATURE_FLAG: {featureFlag}");

var builder = WebApplication.CreateBuilder(args);

// Configure EF Core (InMemory for demo)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase(dbConnection);
});

builder.Services.AddControllers();
var app = builder.Build();

// Seed some demo data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Laptop", Price = 1200 },
            new Product { Name = "Phone", Price = 800 }
        );
        db.SaveChanges();
    }
}

// Map GET API to list products
app.MapGet("/products", async (AppDbContext db) =>
{
    return Results.Ok(db.Products.ToList());
});

// Map GET API to show env info
app.MapGet("/env", () =>
{
    return Results.Ok(new
    {
        DB_CONNECTION = dbConnection,
        SECRET_KEY = secretKey,
        FEATURE_FLAG = featureFlag
    });
});

app.Run();
