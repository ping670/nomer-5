using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.GraphQL;

/// <summary>
/// Root GraphQL queries for clinic data retrieval.
/// </summary>
public class Query
{
    public Task<List<Patient>> GetPatients([Service] IPatientService service, CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    public Task<Patient> GetPatientById(int id, [Service] IPatientService service, CancellationToken cancellationToken) => service.GetByIdAsync(id, cancellationToken);
    public Task<List<Doctor>> GetDoctors([Service] IDoctorService service, CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    public Task<Doctor> GetDoctorById(int id, [Service] IDoctorService service, CancellationToken cancellationToken) => service.GetByIdAsync(id, cancellationToken);
    public Task<List<Specialty>> GetSpecialties([Service] ISpecialtyService service, CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    public Task<List<Doctor>> GetDoctorsBySpecialty(int specialtyId, [Service] IDoctorService service, CancellationToken cancellationToken) => service.GetBySpecialtyAsync(specialtyId, cancellationToken);
    public Task<List<Room>> GetRooms([Service] IRoomService service, CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    public Task<List<TimeOnly>> GetDoctorFreeSlots(int doctorId, DateOnly date, [Service] IDoctorService service, CancellationToken cancellationToken) => service.GetFreeSlotsAsync(doctorId, date, cancellationToken);
    public Task<List<Appointment>> GetAppointments([Service] IAppointmentService service, CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    public Task<Appointment> GetAppointmentById(int id, [Service] IAppointmentService service, CancellationToken cancellationToken) => service.GetByIdAsync(id, cancellationToken);
    public Task<List<Appointment>> GetPatientAppointments(int patientId, [Service] IPatientService service, CancellationToken cancellationToken) => service.GetAppointmentsAsync(patientId, cancellationToken);
    public Task<List<Appointment>> GetDoctorAppointments(int doctorId, [Service] IDoctorService service, CancellationToken cancellationToken) => service.GetAppointmentsAsync(doctorId, cancellationToken);
    public Task<List<Appointment>> GetPatientVisitHistory(int patientId, [Service] IPatientService service, CancellationToken cancellationToken) => service.GetVisitHistoryAsync(patientId, cancellationToken);
    public Task<List<MedicalService>> GetMedicalServices([Service] IMedicalServiceService service, CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    public Task<List<User>> GetUsers([Service] IUserService service, CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
}
