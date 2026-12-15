using Microsoft.EntityFrameworkCore;
using PFM.Backend.Api;
using PFM.Backend.Business;
using PFM.Backend.Data;
using PFM.Backend.Data.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("Default"));

    // Demo data when Seeding:SeedData is true (appsettings.json, also used in Docker);
    // runs during MigrateAsync below and only fills an empty database.
    if (builder.Configuration.GetValue<bool>("Seeding:SeedData"))
    {
        options.UseSeeding(DemoDataSeeder.Seed)
            .UseAsyncSeeding(DemoDataSeeder.SeedAsync);
    }
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularLocalHttp", policy =>
    {
        policy.WithOrigins("https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


// Business layer (data access services + managers) and REST API (controllers, JSON, error handling).
builder.Services.AddBusiness();
builder.Services.AddApi();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// lowercase routes
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();


// Create database/schema on startup if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        
        // Use MigrateAsync() if you have EF Migrations:
        await context.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating or migrating the database.");
        throw; // Stop app startup if the database setup fails
    }
}

// Configure the HTTP request pipeline.

// Global error handling: business exceptions become 404/409/400 problem details
// (see PFM.Backend.Api/ErrorHandling/BusinessExceptionHandler.cs), all other exceptions a 500.
app.UseExceptionHandler();

// Enable Swagger UI
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "v1");
});

app.UseHttpsRedirection();
app.UseCors("AngularLocalHttp"); 

app.MapControllers();

app.Run();
