using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;
using nomer_5.Services.Contracts;
using nomer_5.Services.Exceptions;
using nomer_5.Services.Notifications;
using nomer_5.SignalR;

namespace nomer_5.Services;

public sealed class PatientService(AppDbContext context) : IPatientService
{
    public Task<List<Patient>> GetAllAsync(CancellationToken cancellationToken = default) => context.Patients.ToListAsync(cancellationToken);

    public async Task<Patient> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Patients.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Patient {id} was not found.");

    public async Task<Patient> CreateAsync(Patient item, CancellationToken cancellationToken = default)
    {
        context.Patients.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<Patient> UpdateAsync(int id, Patient item, CancellationToken cancellationToken = default)
    {
        if (id != item.Id) throw new DomainException("Route id and payload id do not match.");
        if (!await context.Patients.AnyAsync(x => x.Id == id, cancellationToken)) throw new NotFoundException($"Patient {id} was not found.");
        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<Patient> DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var patient = await GetByIdAsync(id, cancellationToken);
        patient.IsActive = false;
        await context.SaveChangesAsync(cancellationToken);
        return patient;
    }

    public async Task<List<Appointment>> GetAppointmentsAsync(int patientId, CancellationToken cancellationToken = default)
    {
        _ = await GetByIdAsync(patientId, cancellationToken);
        return await context.Appointments
            .Where(a => a.PatientId == patientId)
            .Include(a => a.Doctor)
            .Include(a => a.MedicalService)
            .Include(a => a.Room)
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Appointment>> GetVisitHistoryAsync(int patientId, CancellationToken cancellationToken = default)
    {
        _ = await GetByIdAsync(patientId, cancellationToken);
        return await context.Appointments
            .Where(a => a.PatientId == patientId && (a.Status == AppointmentStatus.Completed || a.Status == AppointmentStatus.NoShow))
            .Include(a => a.VisitNotes)
            .OrderByDescending(a => a.ScheduledAt)
            .ToListAsync(cancellationToken);
    }
}

public sealed class DoctorService(AppDbContext context, INotificationService notifications) : IDoctorService
{
    public Task<List<Doctor>> GetAllAsync(CancellationToken cancellationToken = default) => context.Doctors.ToListAsync(cancellationToken);

    public async Task<Doctor> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Doctors.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Doctor {id} was not found.");

    public async Task<Doctor> CreateAsync(Doctor item, CancellationToken cancellationToken = default)
    {
        context.Doctors.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<Doctor> UpdateAsync(int id, Doctor item, CancellationToken cancellationToken = default)
    {
        if (id != item.Id) throw new DomainException("Route id and payload id do not match.");
        if (!await context.Doctors.AnyAsync(x => x.Id == id, cancellationToken)) throw new NotFoundException($"Doctor {id} was not found.");
        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<Doctor> DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var doctor = await GetByIdAsync(id, cancellationToken);
        doctor.IsActive = false;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.DoctorDeactivated, new { doctor.Id, doctor.IsActive }, cancellationToken);
        return doctor;
    }

    public async Task<List<Doctor>> GetBySpecialtyAsync(int specialtyId, CancellationToken cancellationToken = default) =>
        await context.DoctorSpecialties.Where(ds => ds.SpecialtyId == specialtyId).Select(ds => ds.Doctor!).Distinct().ToListAsync(cancellationToken);

    public async Task<List<Appointment>> GetAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        _ = await GetByIdAsync(doctorId, cancellationToken);
        return await context.Appointments
            .Where(a => a.DoctorId == doctorId)
            .Include(a => a.Patient)
            .Include(a => a.MedicalService)
            .Include(a => a.Room)
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<DoctorSchedule>> GetScheduleForDateAsync(int doctorId, DateOnly date, CancellationToken cancellationToken = default)
    {
        _ = await GetByIdAsync(doctorId, cancellationToken);
        return await context.DoctorSchedules.Where(s => s.DoctorId == doctorId && s.DayOfWeek == date.DayOfWeek).ToListAsync(cancellationToken);
    }

    public async Task<List<TimeOnly>> GetFreeSlotsAsync(int doctorId, DateOnly date, CancellationToken cancellationToken = default)
    {
        var schedule = await GetScheduleForDateAsync(doctorId, date, cancellationToken);
        if (schedule.Count == 0) return [];
        var taken = await context.Appointments
            .Where(a => a.DoctorId == doctorId && DateOnly.FromDateTime(a.ScheduledAt) == date)
            .Select(a => TimeOnly.FromDateTime(a.ScheduledAt))
            .ToListAsync(cancellationToken);
        var slots = new List<TimeOnly>();
        foreach (var block in schedule.Where(s => !s.IsBlocked))
        {
            var current = block.StartTime;
            while (current < block.EndTime)
            {
                if (!taken.Contains(current)) slots.Add(current);
                current = current.AddMinutes(30);
            }
        }
        return slots.Distinct().OrderBy(x => x).ToList();
    }
}

public sealed class SpecialtyService(AppDbContext context) : ISpecialtyService
{
    public Task<List<Specialty>> GetAllAsync(CancellationToken cancellationToken = default) => context.Specialties.ToListAsync(cancellationToken);
    public async Task<Specialty> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Specialties.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Specialty {id} was not found.");
}

public sealed class DoctorSpecialtyService(AppDbContext context) : IDoctorSpecialtyService
{
    public Task<List<DoctorSpecialty>> GetAllAsync(CancellationToken cancellationToken = default) =>
        context.DoctorSpecialties.Include(x => x.Doctor).Include(x => x.Specialty).ToListAsync(cancellationToken);

    public async Task<DoctorSpecialty> GetByIdAsync(int doctorId, int specialtyId, CancellationToken cancellationToken = default) =>
        await context.DoctorSpecialties.FindAsync([doctorId, specialtyId], cancellationToken)
        ?? throw new NotFoundException($"Doctor specialty ({doctorId},{specialtyId}) was not found.");

    public async Task<DoctorSpecialty> CreateAsync(DoctorSpecialty item, CancellationToken cancellationToken = default)
    {
        context.DoctorSpecialties.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<DoctorSpecialty> UpdateAsync(int doctorId, int specialtyId, DoctorSpecialty item, CancellationToken cancellationToken = default)
    {
        if (doctorId != item.DoctorId || specialtyId != item.SpecialtyId) throw new DomainException("Route and payload keys do not match.");
        if (!await context.DoctorSpecialties.AnyAsync(x => x.DoctorId == doctorId && x.SpecialtyId == specialtyId, cancellationToken))
            throw new NotFoundException($"Doctor specialty ({doctorId},{specialtyId}) was not found.");
        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task DeleteAsync(int doctorId, int specialtyId, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(doctorId, specialtyId, cancellationToken);
        context.DoctorSpecialties.Remove(item);
        await context.SaveChangesAsync(cancellationToken);
    }
}

public sealed class UserService(AppDbContext context) : IUserService
{
    public Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default) => context.Users.ToListAsync(cancellationToken);
    public async Task<User> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Users.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"User {id} was not found.");
}

public sealed class RoomService(AppDbContext context, INotificationService notifications) : IRoomService
{
    public Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default) => context.Rooms.ToListAsync(cancellationToken);
    public async Task<Room> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Rooms.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Room {id} was not found.");
    public async Task<Room> CreateAsync(Room item, CancellationToken cancellationToken = default)
    {
        context.Rooms.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
    public async Task<Room> UpdateAsync(int id, Room item, CancellationToken cancellationToken = default)
    {
        if (id != item.Id) throw new DomainException("Route id and payload id do not match.");
        if (!await context.Rooms.AnyAsync(x => x.Id == id, cancellationToken)) throw new NotFoundException($"Room {id} was not found.");
        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
    public async Task<Room> DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var room = await GetByIdAsync(id, cancellationToken);
        room.IsActive = false;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.RoomDeactivated, new { room.Id, room.IsActive }, cancellationToken);
        return room;
    }
}

public sealed class MedicalServiceService(AppDbContext context) : IMedicalServiceService
{
    public Task<List<MedicalService>> GetAllAsync(CancellationToken cancellationToken = default) => context.MedicalServices.ToListAsync(cancellationToken);
    public async Task<MedicalService> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.MedicalServices.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Medical service {id} was not found.");
    public async Task<MedicalService> CreateAsync(MedicalService item, CancellationToken cancellationToken = default)
    {
        context.MedicalServices.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
    public async Task<MedicalService> UpdateAsync(int id, MedicalService item, CancellationToken cancellationToken = default)
    {
        if (id != item.Id) throw new DomainException("Route id and payload id do not match.");
        if (!await context.MedicalServices.AnyAsync(x => x.Id == id, cancellationToken)) throw new NotFoundException($"Medical service {id} was not found.");
        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
    public async Task<MedicalService> DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        item.IsActive = false;
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
}

public sealed class DoctorScheduleService(AppDbContext context, INotificationService notifications) : IDoctorScheduleService
{
    public Task<List<DoctorSchedule>> GetAllAsync(CancellationToken cancellationToken = default) => context.DoctorSchedules.ToListAsync(cancellationToken);
    public async Task<DoctorSchedule> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.DoctorSchedules.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Schedule {id} was not found.");
    public async Task<DoctorSchedule> CreateAsync(DoctorSchedule item, CancellationToken cancellationToken = default)
    {
        if (item.StartTime >= item.EndTime) throw new DomainException("StartTime must be before EndTime.");
        if (!await context.Doctors.AnyAsync(d => d.Id == item.DoctorId && d.IsActive, cancellationToken))
            throw new DomainException("Doctor does not exist or is inactive.");
        var overlap = await context.DoctorSchedules.AnyAsync(s =>
            s.DoctorId == item.DoctorId &&
            s.DayOfWeek == item.DayOfWeek &&
            item.StartTime < s.EndTime &&
            s.StartTime < item.EndTime, cancellationToken);
        if (overlap) throw new DomainException("Schedule block overlaps with existing schedule.");
        context.DoctorSchedules.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
    public async Task<DoctorSchedule> UpdateAsync(int id, DoctorSchedule item, CancellationToken cancellationToken = default)
    {
        if (id != item.Id) throw new DomainException("Route id and payload id do not match.");
        if (!await context.DoctorSchedules.AnyAsync(x => x.Id == id, cancellationToken)) throw new NotFoundException($"Schedule {id} was not found.");
        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
    public async Task<DoctorSchedule> BlockAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        item.IsBlocked = true;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.ScheduleBlocked, new { item.Id, item.DoctorId, item.DayOfWeek }, cancellationToken);
        return item;
    }
}

public sealed class AppointmentService(AppDbContext context, INotificationService notifications) : IAppointmentService
{
    public async Task<List<Appointment>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Include(a => a.Room).Include(a => a.MedicalService).ToListAsync(cancellationToken);

    public async Task<Appointment> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Appointments.Include(a => a.VisitNotes).FirstOrDefaultAsync(a => a.Id == id, cancellationToken) ??
        throw new NotFoundException($"Appointment {id} was not found.");

    public async Task<Appointment> CreateAsync(Appointment item, CancellationToken cancellationToken = default)
    {
        await EnsureReferencesValid(item, cancellationToken);
        await EnsureNoConflicts(item.DoctorId, item.RoomId, item.ScheduledAt, item.Id, cancellationToken);
        context.Appointments.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.AppointmentCreated, new { item.Id, item.DoctorId, item.PatientId, item.ScheduledAt }, cancellationToken);
        return item;
    }

    public async Task<Appointment> ConfirmAsync(int id, AppointmentActionRequest request, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        EnsureMutable(item);
        item.Status = AppointmentStatus.Confirmed;
        item.ConfirmedByUserId = request.UserId;
        item.UpdatedByUserId = request.UserId;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.AppointmentConfirmed, new { item.Id, item.Status, request.UserId }, cancellationToken);
        return item;
    }

    public async Task<Appointment> CancelAsync(int id, AppointmentActionRequest request, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        EnsureMutable(item);
        item.Status = AppointmentStatus.Cancelled;
        item.CanceledByUserId = request.UserId;
        item.UpdatedByUserId = request.UserId;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.AppointmentCanceled, new { item.Id, item.Status, request.UserId }, cancellationToken);
        return item;
    }

    public async Task<Appointment> RescheduleAsync(int id, RescheduleRequest request, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        EnsureMutable(item);
        await EnsureNoConflicts(item.DoctorId, item.RoomId, request.NewDateTime, item.Id, cancellationToken);
        item.ScheduledAt = request.NewDateTime;
        item.UpdatedByUserId = request.UserId;
        item.Status = AppointmentStatus.Pending;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.AppointmentRescheduled, new { item.Id, item.ScheduledAt, request.UserId }, cancellationToken);
        return item;
    }

    public async Task<Appointment> MarkCompletedAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        if (item.Status == AppointmentStatus.Cancelled) throw new DomainException("Canceled appointments cannot be completed.");
        item.Status = AppointmentStatus.Completed;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.AppointmentCompleted, new { item.Id, item.Status }, cancellationToken);
        return item;
    }

    public async Task<Appointment> MarkNoShowAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        if (item.Status == AppointmentStatus.Cancelled) throw new DomainException("Canceled appointments cannot be marked as no-show.");
        item.Status = AppointmentStatus.NoShow;
        await context.SaveChangesAsync(cancellationToken);
        await notifications.PublishAsync(HubEvents.AppointmentNoShow, new { item.Id, item.Status }, cancellationToken);
        return item;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await GetByIdAsync(id, cancellationToken);
        context.Appointments.Remove(item);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureMutable(Appointment item)
    {
        if (item.Status is AppointmentStatus.Cancelled or AppointmentStatus.Completed or AppointmentStatus.NoShow)
            throw new DomainException("Appointment status does not allow this operation.");
    }

    private async Task EnsureNoConflicts(int doctorId, int roomId, DateTime scheduledAt, int appointmentId, CancellationToken cancellationToken)
    {
        var doctorConflict = await context.Appointments.AnyAsync(a =>
            a.Id != appointmentId &&
            a.DoctorId == doctorId &&
            a.ScheduledAt == scheduledAt &&
            a.Status != AppointmentStatus.Cancelled, cancellationToken);
        if (doctorConflict) throw new DomainException("Doctor already has an appointment at this time.");

        var roomConflict = await context.Appointments.AnyAsync(a =>
            a.Id != appointmentId &&
            a.RoomId == roomId &&
            a.ScheduledAt == scheduledAt &&
            a.Status != AppointmentStatus.Cancelled, cancellationToken);
        if (roomConflict) throw new DomainException("Room is already booked for this time.");
    }

    private async Task EnsureReferencesValid(Appointment item, CancellationToken cancellationToken)
    {
        if (!await context.Patients.AnyAsync(x => x.Id == item.PatientId && x.IsActive, cancellationToken) ||
            !await context.Doctors.AnyAsync(x => x.Id == item.DoctorId && x.IsActive, cancellationToken) ||
            !await context.Rooms.AnyAsync(x => x.Id == item.RoomId && x.IsActive, cancellationToken) ||
            !await context.MedicalServices.AnyAsync(x => x.Id == item.MedicalServiceId && x.IsActive, cancellationToken))
            throw new DomainException("One or more referenced entities do not exist or are inactive.");
    }
}

public sealed class VisitNoteService(AppDbContext context) : IVisitNoteService
{
    public Task<List<VisitNote>> GetAllAsync(CancellationToken cancellationToken = default) => context.VisitNotes.ToListAsync(cancellationToken);
    public async Task<VisitNote> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.VisitNotes.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Visit note {id} was not found.");
    public async Task<VisitNote> AddAsync(VisitNote item, CancellationToken cancellationToken = default)
    {
        if (!await context.Appointments.AnyAsync(a => a.Id == item.AppointmentId, cancellationToken))
            throw new DomainException("Referenced appointment does not exist.");
        if (item.CreatedByUserId.HasValue && !await context.Users.AnyAsync(u => u.Id == item.CreatedByUserId.Value, cancellationToken))
            throw new DomainException("Referenced user does not exist.");
        context.VisitNotes.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
}
