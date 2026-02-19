using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Configure SQLite database
// TODO: Connection string contains database path. In production, ensure proper file permissions.
builder.Services.AddDbContext<SecureDataDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=securedata.db"));

// Register crypto services
// TODO: Currently using DummyCryptoService (insecure base64 encoding).
// We will switch to AesCryptoService once it's implemented in lectures.
builder.Services.AddScoped<ICryptoService, DummyCryptoService>();

// TODO: Register IDataProtectionService once it's implemented
// builder.Services.AddScoped<IDataProtectionService, DataProtectionService>();

// Register audit logger
// TODO: This service currently logs too much PII. We'll improve it in later lectures.
builder.Services.AddScoped<IAuditLogger, AuditLoggerService>();

// TODO: Register DataRetentionService as a background service
// builder.Services.AddHostedService<DataRetentionService>();

var app = builder.Build();

// Automatically apply migrations and create/update database on startup
// TODO: In production, consider using a more controlled migration strategy
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SecureDataDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
