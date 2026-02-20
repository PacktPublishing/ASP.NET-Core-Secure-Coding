using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace PulseClinic.Api.IntegrationTests;

/// <summary>
/// Basic integration tests to verify the API starts and responds.
/// These tests intentionally do NOT test security features - vulnerabilities are by design.
/// </summary>
public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Swagger_Returns_Success()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/swagger/index.html");

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Get_IntakesSearch_Returns_Success()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/intakes/search");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.NotEmpty(content);
    }

    [Fact]
    public async Task Get_AppointmentsSearch_Returns_Success()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/appointments/search");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_Intake_Creates_Record()
    {
        // Arrange
        var request = new
        {
            FullName = "Test Patient",
            Email = "test@example.com",
            DateOfBirth = "1990-01-01",
            Phone = "+1-555-1234",
            Allergies = "None",
            Symptoms = "Test symptoms",
            PreferredVisitDate = "2025-12-20"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/intakes", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Post_Appointment_Creates_Record()
    {
        // Arrange
        var patientId = Guid.Parse("11111111-1111-1111-1111-111111111111"); // Seeded patient
        var request = new
        {
            PatientIntakeId = patientId,
            Reason = "Test appointment",
            Notes = "Test notes",
            Status = "Requested"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/appointments", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Post_StaffNote_Creates_Record()
    {
        // Arrange
        var patientId = Guid.Parse("11111111-1111-1111-1111-111111111111"); // Seeded patient
        var request = new
        {
            PatientIntakeId = patientId,
            Author = "Test Doctor",
            Body = "Test note body"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/staffnotes", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Get_StaffNotePreview_Returns_Html()
    {
        // Arrange
        var noteId = Guid.Parse("66666666-6666-6666-6666-666666666666"); // Seeded note

        // Act
        var response = await _client.GetAsync($"/api/staffnotes/preview/{noteId}");

        // Assert
        response.EnsureSuccessStatusCode();
        var contentType = response.Content.Headers.ContentType?.MediaType;
        Assert.Equal("text/html", contentType);
    }

    [Fact]
    public async Task Get_FilesList_Returns_Success()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/files");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
