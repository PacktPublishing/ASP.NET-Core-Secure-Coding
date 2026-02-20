using PulseClinic.Data.Entities;
using System.Security.Cryptography;
using System.Text;

namespace PulseClinic.Data;

/// <summary>
/// Seeds the database with sample data for demonstration purposes.
/// </summary>
public static class DatabaseSeeder
{
    public static void SeedDatabase(PulseClinicDbContext context)
    {
        // Only seed if database is empty
        if (context.PatientIntakes.Any())
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;

        // Create sample patient intakes
        var patient1 = new PatientIntake
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FullName = "John Smith",
            Email = "john.smith@example.com",
            DateOfBirth = new DateOnly(1985, 3, 15),
            Phone = "+1-555-0100",
            Allergies = "Penicillin, Pollen",
            Symptoms = "Persistent cough and fever for 3 days",
            PreferredVisitDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
            CreatedOn = now.AddDays(-10)
        };

        var patient2 = new PatientIntake
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            DateOfBirth = new DateOnly(1990, 7, 22),
            Phone = "+1-555-0200",
            Allergies = "None",
            Symptoms = "Severe headache and dizziness",
            PreferredVisitDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
            CreatedOn = now.AddDays(-7)
        };

        var patient3 = new PatientIntake
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            FullName = "Robert Johnson",
            Email = "robert.j@example.com",
            DateOfBirth = new DateOnly(1978, 11, 8),
            Phone = "+1-555-0300",
            Allergies = "Shellfish, Latex",
            Symptoms = "Chest pain and shortness of breath",
            PreferredVisitDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            CreatedOn = now.AddDays(-5)
        };

        context.PatientIntakes.AddRange(patient1, patient2, patient3);

        // Create appointment requests
        var appointment1 = new AppointmentRequest
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            PatientIntakeId = patient1.Id,
            Reason = "General checkup and prescription refill",
            Notes = "Patient requests early morning slot if possible",
            Status = "Requested",
            CreatedOn = now.AddDays(-9)
        };

        var appointment2 = new AppointmentRequest
        {
            Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
            PatientIntakeId = patient2.Id,
            Reason = "Neurological consultation",
            Notes = "Recurring migraines - needs specialist referral",
            Status = "Approved",
            CreatedOn = now.AddDays(-6)
        };

        context.AppointmentRequests.AddRange(appointment1, appointment2);

        // Create staff notes
        var note1 = new StaffNote
        {
            Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
            PatientIntakeId = patient1.Id,
            Author = "Dr. Emily Carter",
            Body = "Patient appears stable. Recommended rest and fluids. Follow-up in 1 week.",
            CreatedOn = now.AddDays(-8)
        };

        var note2 = new StaffNote
        {
            Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
            PatientIntakeId = patient2.Id,
            Author = "Dr. Michael Brown",
            Body = "Ordered CT scan to rule out structural issues. Patient advised to avoid bright lights.",
            CreatedOn = now.AddDays(-5)
        };

        var note3 = new StaffNote
        {
            Id = Guid.Parse("88888888-8888-8888-8888-888888888888"),
            PatientIntakeId = patient3.Id,
            Author = "Nurse Sarah Williams",
            Body = "Vitals checked: BP 140/90, HR 88. Patient waiting for doctor.",
            CreatedOn = now.AddDays(-4)
        };

        context.StaffNotes.AddRange(note1, note2, note3);

        // Create sample uploaded files (metadata only, no actual files)
        var file1 = new UploadedFile
        {
            Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
            PatientIntakeId = patient1.Id,
            OriginalFileName = "lab_results.pdf",
            StoredFileName = "lab_results.pdf",
            ContentType = "application/pdf",
            Size = 245760,
            Sha256 = ComputeSha256("sample-lab-results-content"),
            ScanStatus = "Uploaded",
            CreatedOn = now.AddDays(-9)
        };

        var file2 = new UploadedFile
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            PatientIntakeId = patient2.Id,
            OriginalFileName = "ct_scan_images.zip",
            StoredFileName = "ct_scan_images.zip",
            ContentType = "application/zip",
            Size = 1048576,
            Sha256 = ComputeSha256("sample-ct-scan-content"),
            ScanStatus = "Uploaded",
            CreatedOn = now.AddDays(-6)
        };

        context.UploadedFiles.AddRange(file1, file2);

        context.SaveChanges();
    }

    private static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
