using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PulseClinic.Data;

/// <summary>
/// Design-time factory for creating DbContext instances during migrations.
/// </summary>
public class PulseClinicDbContextFactory : IDesignTimeDbContextFactory<PulseClinicDbContext>
{
    public PulseClinicDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PulseClinicDbContext>();
        
        // Use a temporary SQLite connection for migrations
        optionsBuilder.UseSqlite("Data Source=pulseclinic.db");

        return new PulseClinicDbContext(optionsBuilder.Options);
    }
}
