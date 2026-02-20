using Microsoft.EntityFrameworkCore;
using PulseClinic.Api.Models;
using PulseClinic.Api.Services;
using PulseClinic.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "PulseClinic Intake API",
        Version = "v1",
        Description = "INTENTIONALLY VULNERABLE API for teaching input validation and injection defense. DO NOT USE IN PRODUCTION."
    });
});

// Configure SQLite database
var dbPath = Path.Combine("pulseclinic.db");
builder.Services.AddDbContext<PulseClinicDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.Configure<FileValidationOptions>(
    builder.Configuration.GetSection("FileValidation"));

builder.Services.AddSingleton<IFileValidationService, FileValidationService>();

builder.Services.Configure<ClamAvOptions>(builder.Configuration.GetSection("ClamAV"));
builder.Services.AddSingleton<IAntivirusScanner, ClamAvScanner>();

var app = builder.Build();

// Apply migrations and seed database automatically
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PulseClinicDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("Applying database migrations...");
        await context.Database.MigrateAsync();
        
        logger.LogInformation("Seeding database...");
        DatabaseSeeder.SeedDatabase(context);
        
        logger.LogInformation("Database initialization complete. DB file: {DbPath}", dbPath);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred during database initialization");
        throw;
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
