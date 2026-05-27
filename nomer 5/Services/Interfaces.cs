using nomer_5.Models;
using nomer_5.Services.Contracts;

namespace nomer_5.Services;

public interface IPatientService
{
    Task<List<Patient>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Patient> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Patient> CreateAsync(Patient item, CancellationToken cancellationToken = default);
    Task<Patient> UpdateAsync(int id, Patient item, CancellationToken cancellationToken = default);
    Task<Patient> DeactivateAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Appointment>> GetAppointmentsAsync(int patientId, CancellationToken cancellationToken = default);
    Task<List<Appointment>> GetVisitHistoryAsync(int patientId, CancellationToken cancellationToken = default);
}

public interface IDoctorService
{
    Task<List<Doctor>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Doctor> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Doctor> CreateAsync(Doctor item, CancellationToken cancellationToken = default);
    Task<Doctor> UpdateAsync(int id, Doctor item, CancellationToken cancellationToken = default);
    Task<Doctor> DeactivateAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Doctor>> GetBySpecialtyAsync(int specialtyId, CancellationToken cancellationToken = default);
    Task<List<Appointment>> GetAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default);
    Task<List<DoctorSchedule>> GetScheduleForDateAsync(int doctorId, DateOnly date, CancellationToken cancellationToken = default);
    Task<List<TimeOnly>> GetFreeSlotsAsync(int doctorId, DateOnly date, CancellationToken cancellationToken = default);
}

public interface ISpecialtyService
{
    Task<List<Specialty>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Specialty> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

public interface IDoctorSpecialtyService
{
    Task<List<DoctorSpecialty>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DoctorSpecialty> GetByIdAsync(int doctorId, int specialtyId, CancellationToken cancellationToken = default);
    Task<DoctorSpecialty> CreateAsync(DoctorSpecialty item, CancellationToken cancellationToken = default);
    Task<DoctorSpecialty> UpdateAsync(int doctorId, int specialtyId, DoctorSpecialty item, CancellationToken cancellationToken = default);
    Task DeleteAsync(int doctorId, int specialtyId, CancellationToken cancellationToken = default);
}

public interface IUserService
{
    Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<User> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}

public interface IRoomService
{
    Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Room> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Room> CreateAsync(Room item, CancellationToken cancellationToken = default);
    Task<Room> UpdateAsync(int id, Room item, CancellationToken cancellationToken = default);
    Task<Room> DeactivateAsync(int id, CancellationToken cancellationToken = default);
}

public interface IMedicalServiceService
{
    Task<List<MedicalService>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MedicalService> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<MedicalService> CreateAsync(MedicalService item, CancellationToken cancellationToken = default);
    Task<MedicalService> UpdateAsync(int id, MedicalService item, CancellationToken cancellationToken = default);
    Task<MedicalService> DeactivateAsync(int id, CancellationToken cancellationToken = default);
}

public interface IDoctorScheduleService
{
    Task<List<DoctorSchedule>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DoctorSchedule> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DoctorSchedule> CreateAsync(DoctorSchedule item, CancellationToken cancellationToken = default);
    Task<DoctorSchedule> UpdateAsync(int id, DoctorSchedule item, CancellationToken cancellationToken = default);
    Task<DoctorSchedule> BlockAsync(int id, CancellationToken cancellationToken = default);
}

public interface IAppointmentService
{
    Task<List<Appointment>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Appointment> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Appointment> CreateAsync(Appointment item, CancellationToken cancellationToken = default);
    Task<Appointment> ConfirmAsync(int id, AppointmentActionRequest request, CancellationToken cancellationToken = default);
    Task<Appointment> CancelAsync(int id, AppointmentActionRequest request, CancellationToken cancellationToken = default);
    Task<Appointment> RescheduleAsync(int id, RescheduleRequest request, CancellationToken cancellationToken = default);
    Task<Appointment> MarkCompletedAsync(int id, CancellationToken cancellationToken = default);
    Task<Appointment> MarkNoShowAsync(int id, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IVisitNoteService
{
    Task<List<VisitNote>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<VisitNote> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<VisitNote> AddAsync(VisitNote item, CancellationToken cancellationToken = default);
}
