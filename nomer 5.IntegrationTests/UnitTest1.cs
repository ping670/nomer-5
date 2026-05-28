using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using nomer_5.Models;

namespace nomer_5.IntegrationTests;

public class RestIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public RestIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetPatients_ReturnsSuccess()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/patients");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetPatientById_NotFound_ForMissingId()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/patients/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateAndConfirmAppointment_Succeeds()
    {
        using var client = _factory.CreateClient();
        var (patientId, doctorId, roomId, medicalServiceId) = await CreateAppointmentRefs(client);
        var appointment = await CreateAppointment(client, patientId, doctorId, roomId, medicalServiceId, DateTime.UtcNow.AddDays(1));
        var confirmResponse = await client.PatchAsJsonAsync($"/api/appointments/{appointment.Id}/confirm", new { userId = 1 });
        Assert.Equal(HttpStatusCode.OK, confirmResponse.StatusCode);
    }

    [Fact]
    public async Task RescheduleAppointment_Succeeds()
    {
        using var client = _factory.CreateClient();
        var (patientId, doctorId, roomId, medicalServiceId) = await CreateAppointmentRefs(client);
        var appointment = await CreateAppointment(client, patientId, doctorId, roomId, medicalServiceId, DateTime.UtcNow.AddDays(1));
        var response = await client.PatchAsJsonAsync($"/api/appointments/{appointment.Id}/reschedule", new { newDateTime = DateTime.UtcNow.AddDays(2), userId = 1 });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_Fails_OnScheduleConflict()
    {
        using var client = _factory.CreateClient();
        var (patientId, doctorId, roomId, medicalServiceId) = await CreateAppointmentRefs(client);
        var at = DateTime.UtcNow.AddDays(1);
        await CreateAppointment(client, patientId, doctorId, roomId, medicalServiceId, at);
        var second = await client.PostAsJsonAsync("/api/appointments", new Appointment
        {
            PatientId = patientId,
            DoctorId = doctorId,
            RoomId = roomId,
            MedicalServiceId = medicalServiceId,
            ScheduledAt = at
        });
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_Fails_WithInvalidReferences()
    {
        using var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/appointments", new Appointment
        {
            PatientId = 111,
            DoctorId = 222,
            RoomId = 333,
            MedicalServiceId = 444,
            ScheduledAt = DateTime.UtcNow.AddDays(1)
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task BlockSchedule_Succeeds()
    {
        using var client = _factory.CreateClient();
        var (_, doctorId, _, _) = await CreateAppointmentRefs(client);
        var scheduleResponse = await client.PostAsJsonAsync("/api/doctorschedules", new DoctorSchedule
        {
            DoctorId = doctorId,
            DayOfWeek = DayOfWeek.Monday,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(11, 0)
        });
        var schedule = await scheduleResponse.Content.ReadFromJsonAsync<DoctorSchedule>();
        var block = await client.PatchAsync($"/api/doctorschedules/{schedule!.Id}/block", null);
        Assert.Equal(HttpStatusCode.OK, block.StatusCode);
    }

    [Fact]
    public async Task DeactivatedDoctor_CannotReceiveSchedule()
    {
        using var client = _factory.CreateClient();
        var (_, doctorId, _, _) = await CreateAppointmentRefs(client);
        var deactivate = await client.DeleteAsync($"/api/doctors/{doctorId}");
        Assert.Equal(HttpStatusCode.NoContent, deactivate.StatusCode);

        var scheduleResponse = await client.PostAsJsonAsync("/api/doctorschedules", new DoctorSchedule
        {
            DoctorId = doctorId,
            DayOfWeek = DayOfWeek.Monday,
            StartTime = new TimeOnly(13, 0),
            EndTime = new TimeOnly(14, 0)
        });
        Assert.Equal(HttpStatusCode.BadRequest, scheduleResponse.StatusCode);
    }

    private static async Task<(int patientId, int doctorId, int roomId, int medicalServiceId)> CreateAppointmentRefs(HttpClient client)
    {
        var patient = await (await client.PostAsJsonAsync("/api/patients", new Patient { FirstName = "P", LastName = "One", DateOfBirth = new DateOnly(1992, 1, 1) }))
            .Content.ReadFromJsonAsync<Patient>();
        var doctor = await (await client.PostAsJsonAsync("/api/doctors", new Doctor { FirstName = "D", LastName = "One" }))
            .Content.ReadFromJsonAsync<Doctor>();
        var room = await (await client.PostAsJsonAsync("/api/rooms", new Room { Name = "101", Floor = 1 }))
            .Content.ReadFromJsonAsync<Room>();
        var medicalService = await (await client.PostAsJsonAsync("/api/medicalservices", new MedicalService { Name = "Exam", DurationMinutes = 30, Price = 50 }))
            .Content.ReadFromJsonAsync<MedicalService>();
        return (patient!.Id, doctor!.Id, room!.Id, medicalService!.Id);
    }

    private static async Task<Appointment> CreateAppointment(HttpClient client, int patientId, int doctorId, int roomId, int medicalServiceId, DateTime scheduledAt)
    {
        var response = await client.PostAsJsonAsync("/api/appointments", new Appointment
        {
            PatientId = patientId,
            DoctorId = doctorId,
            RoomId = roomId,
            MedicalServiceId = medicalServiceId,
            ScheduledAt = scheduledAt
        });

        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Appointment>())!;
    }
}
