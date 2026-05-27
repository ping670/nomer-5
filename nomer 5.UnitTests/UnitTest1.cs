using Microsoft.EntityFrameworkCore;
using Moq;
using nomer_5.Data;
using nomer_5.Models;
using nomer_5.Services;
using nomer_5.Services.Contracts;
using nomer_5.Services.Exceptions;
using nomer_5.Services.Notifications;

namespace nomer_5.UnitTests;

public class ServiceRulesTests
{
    private static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }

    private static async Task SeedReferences(AppDbContext ctx)
    {
        ctx.Patients.Add(new Patient { Id = 1, FirstName = "P", LastName = "One", DateOfBirth = new DateOnly(1990, 1, 1), IsActive = true });
        ctx.Doctors.Add(new Doctor { Id = 1, FirstName = "D", LastName = "One", IsActive = true });
        ctx.Rooms.Add(new Room { Id = 1, Name = "101", Floor = 1, IsActive = true });
        ctx.MedicalServices.Add(new MedicalService { Id = 1, Name = "Exam", DurationMinutes = 30, Price = 50, IsActive = true });
        ctx.Users.Add(new User { Id = 1, Username = "admin", Role = "admin" });
        await ctx.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateAppointment_Succeeds_WithValidReferences()
    {
        using var ctx = CreateContext(nameof(CreateAppointment_Succeeds_WithValidReferences));
        await SeedReferences(ctx);
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        var item = await service.CreateAsync(new Appointment { PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = DateTime.UtcNow.AddHours(2) });
        Assert.True(item.Id > 0);
    }

    [Fact]
    public async Task CreateAppointment_Throws_WhenPatientInactive()
    {
        using var ctx = CreateContext(nameof(CreateAppointment_Throws_WhenPatientInactive));
        await SeedReferences(ctx);
        ctx.Patients.Single().IsActive = false;
        await ctx.SaveChangesAsync();
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(new Appointment { PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = DateTime.UtcNow.AddHours(2) }));
    }

    [Fact]
    public async Task CreateAppointment_Throws_OnDoctorConflict()
    {
        using var ctx = CreateContext(nameof(CreateAppointment_Throws_OnDoctorConflict));
        await SeedReferences(ctx);
        var at = DateTime.UtcNow.AddHours(3);
        ctx.Appointments.Add(new Appointment { PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = at, Status = AppointmentStatus.Pending });
        await ctx.SaveChangesAsync();
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(new Appointment { PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = at }));
    }

    [Fact]
    public async Task ConfirmAppointment_ChangesStatus()
    {
        using var ctx = CreateContext(nameof(ConfirmAppointment_ChangesStatus));
        await SeedReferences(ctx);
        ctx.Appointments.Add(new Appointment { Id = 3, PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = DateTime.UtcNow.AddHours(4) });
        await ctx.SaveChangesAsync();
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        var updated = await service.ConfirmAsync(3, new AppointmentActionRequest(1));
        Assert.Equal(AppointmentStatus.Confirmed, updated.Status);
    }

    [Fact]
    public async Task CancelAppointment_ChangesStatus()
    {
        using var ctx = CreateContext(nameof(CancelAppointment_ChangesStatus));
        await SeedReferences(ctx);
        ctx.Appointments.Add(new Appointment { Id = 4, PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = DateTime.UtcNow.AddHours(4) });
        await ctx.SaveChangesAsync();
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        var updated = await service.CancelAsync(4, new AppointmentActionRequest(1));
        Assert.Equal(AppointmentStatus.Cancelled, updated.Status);
    }

    [Fact]
    public async Task RescheduleAppointment_ResetsToPending()
    {
        using var ctx = CreateContext(nameof(RescheduleAppointment_ResetsToPending));
        await SeedReferences(ctx);
        ctx.Appointments.Add(new Appointment { Id = 5, PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = DateTime.UtcNow.AddHours(4), Status = AppointmentStatus.Confirmed });
        await ctx.SaveChangesAsync();
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        var updated = await service.RescheduleAsync(5, new RescheduleRequest(DateTime.UtcNow.AddDays(1), 1));
        Assert.Equal(AppointmentStatus.Pending, updated.Status);
    }

    [Fact]
    public async Task CompleteAppointment_Throws_WhenCanceled()
    {
        using var ctx = CreateContext(nameof(CompleteAppointment_Throws_WhenCanceled));
        await SeedReferences(ctx);
        ctx.Appointments.Add(new Appointment { Id = 6, PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = DateTime.UtcNow.AddHours(4), Status = AppointmentStatus.Cancelled });
        await ctx.SaveChangesAsync();
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        await Assert.ThrowsAsync<DomainException>(() => service.MarkCompletedAsync(6));
    }

    [Fact]
    public async Task NoShowAppointment_Throws_WhenCanceled()
    {
        using var ctx = CreateContext(nameof(NoShowAppointment_Throws_WhenCanceled));
        await SeedReferences(ctx);
        ctx.Appointments.Add(new Appointment { Id = 7, PatientId = 1, DoctorId = 1, RoomId = 1, MedicalServiceId = 1, ScheduledAt = DateTime.UtcNow.AddHours(4), Status = AppointmentStatus.Cancelled });
        await ctx.SaveChangesAsync();
        var service = new AppointmentService(ctx, Mock.Of<INotificationService>());
        await Assert.ThrowsAsync<DomainException>(() => service.MarkNoShowAsync(7));
    }

    [Fact]
    public async Task ScheduleCreate_Throws_WhenInvalidRange()
    {
        using var ctx = CreateContext(nameof(ScheduleCreate_Throws_WhenInvalidRange));
        await SeedReferences(ctx);
        var service = new DoctorScheduleService(ctx, Mock.Of<INotificationService>());
        await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(new DoctorSchedule { DoctorId = 1, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(10, 0) }));
    }

    [Fact]
    public async Task ScheduleCreate_Throws_WhenOverlap()
    {
        using var ctx = CreateContext(nameof(ScheduleCreate_Throws_WhenOverlap));
        await SeedReferences(ctx);
        ctx.DoctorSchedules.Add(new DoctorSchedule { DoctorId = 1, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(12, 0) });
        await ctx.SaveChangesAsync();
        var service = new DoctorScheduleService(ctx, Mock.Of<INotificationService>());
        await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(new DoctorSchedule { DoctorId = 1, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeOnly(11, 0), EndTime = new TimeOnly(13, 0) }));
    }

    [Fact]
    public async Task ScheduleBlock_SetsIsBlocked()
    {
        using var ctx = CreateContext(nameof(ScheduleBlock_SetsIsBlocked));
        await SeedReferences(ctx);
        ctx.DoctorSchedules.Add(new DoctorSchedule { Id = 9, DoctorId = 1, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(10, 0) });
        await ctx.SaveChangesAsync();
        var service = new DoctorScheduleService(ctx, Mock.Of<INotificationService>());
        var blocked = await service.BlockAsync(9);
        Assert.True(blocked.IsBlocked);
    }

    [Fact]
    public async Task PatientDeactivate_SetsIsActiveFalse()
    {
        using var ctx = CreateContext(nameof(PatientDeactivate_SetsIsActiveFalse));
        await SeedReferences(ctx);
        var service = new PatientService(ctx);
        var patient = await service.DeactivateAsync(1);
        Assert.False(patient.IsActive);
    }
}
