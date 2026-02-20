using Microsoft.EntityFrameworkCore;
using PulseClinic.Data.Entities;

namespace PulseClinic.Data;

/// <summary>
/// Database context for PulseClinic intake system.
/// </summary>
public class PulseClinicDbContext : DbContext
{
    public PulseClinicDbContext(DbContextOptions<PulseClinicDbContext> options)
        : base(options)
    {
    }

    public DbSet<PatientIntake> PatientIntakes => Set<PatientIntake>();
    public DbSet<AppointmentRequest> AppointmentRequests => Set<AppointmentRequest>();
    public DbSet<StaffNote> StaffNotes => Set<StaffNote>();
    public DbSet<UploadedFile> UploadedFiles => Set<UploadedFile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PatientIntake configuration
        modelBuilder.Entity<PatientIntake>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired();
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.Phone).IsRequired();
            entity.Property(e => e.Allergies).IsRequired();
            entity.Property(e => e.Symptoms).IsRequired();
            
            entity.HasMany(e => e.AppointmentRequests)
                .WithOne(e => e.PatientIntake)
                .HasForeignKey(e => e.PatientIntakeId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasMany(e => e.StaffNotes)
                .WithOne(e => e.PatientIntake)
                .HasForeignKey(e => e.PatientIntakeId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasMany(e => e.UploadedFiles)
                .WithOne(e => e.PatientIntake)
                .HasForeignKey(e => e.PatientIntakeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // AppointmentRequest configuration
        modelBuilder.Entity<AppointmentRequest>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Reason).IsRequired();
            entity.Property(e => e.Notes).IsRequired();
            entity.Property(e => e.Status).IsRequired();
        });

        // StaffNote configuration
        modelBuilder.Entity<StaffNote>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Author).IsRequired();
            entity.Property(e => e.Body).IsRequired();
        });

        // UploadedFile configuration
        modelBuilder.Entity<UploadedFile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OriginalFileName).IsRequired();
            entity.Property(e => e.StoredFileName).IsRequired();
            entity.Property(e => e.ContentType).IsRequired();
            entity.Property(e => e.Sha256).IsRequired();
            entity.Property(e => e.ScanStatus).IsRequired();
        });
    }
}
