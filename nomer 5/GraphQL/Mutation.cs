using nomer_5.Models;
using nomer_5.Services;
using nomer_5.Services.Contracts;

namespace nomer_5.GraphQL;

/// <summary>
/// Root GraphQL mutations for clinic workflows.
/// </summary>
public class Mutation
{
    public Task<Patient> CreatePatient(Patient input, [Service] IPatientService service, CancellationToken cancellationToken) => service.CreateAsync(input, cancellationToken);
    public Task<Patient> UpdatePatient(int id, Patient input, [Service] IPatientService service, CancellationToken cancellationToken) => service.UpdateAsync(id, input, cancellationToken);
    public Task<Patient> DeactivatePatient(int id, [Service] IPatientService service, CancellationToken cancellationToken) => service.DeactivateAsync(id, cancellationToken);

    public Task<Doctor> CreateDoctor(Doctor input, [Service] IDoctorService service, CancellationToken cancellationToken) => service.CreateAsync(input, cancellationToken);
    public Task<Doctor> UpdateDoctor(int id, Doctor input, [Service] IDoctorService service, CancellationToken cancellationToken) => service.UpdateAsync(id, input, cancellationToken);
    public Task<Doctor> DeactivateDoctor(int id, [Service] IDoctorService service, CancellationToken cancellationToken) => service.DeactivateAsync(id, cancellationToken);

    public Task<Room> CreateRoom(Room input, [Service] IRoomService service, CancellationToken cancellationToken) => service.CreateAsync(input, cancellationToken);
    public Task<Room> UpdateRoom(int id, Room input, [Service] IRoomService service, CancellationToken cancellationToken) => service.UpdateAsync(id, input, cancellationToken);
    public Task<Room> DeactivateRoom(int id, [Service] IRoomService service, CancellationToken cancellationToken) => service.DeactivateAsync(id, cancellationToken);

    public Task<MedicalService> CreateMedicalService(MedicalService input, [Service] IMedicalServiceService service, CancellationToken cancellationToken) => service.CreateAsync(input, cancellationToken);
    public Task<MedicalService> UpdateMedicalService(int id, MedicalService input, [Service] IMedicalServiceService service, CancellationToken cancellationToken) => service.UpdateAsync(id, input, cancellationToken);
    public Task<MedicalService> DeactivateMedicalService(int id, [Service] IMedicalServiceService service, CancellationToken cancellationToken) => service.DeactivateAsync(id, cancellationToken);

    public Task<DoctorSchedule> CreateSchedule(DoctorSchedule input, [Service] IDoctorScheduleService service, CancellationToken cancellationToken) => service.CreateAsync(input, cancellationToken);
    public Task<DoctorSchedule> BlockSchedule(int id, [Service] IDoctorScheduleService service, CancellationToken cancellationToken) => service.BlockAsync(id, cancellationToken);

    public Task<Appointment> CreateAppointment(Appointment input, [Service] IAppointmentService service, CancellationToken cancellationToken) => service.CreateAsync(input, cancellationToken);
    public Task<Appointment> ConfirmAppointment(int id, int userId, [Service] IAppointmentService service, CancellationToken cancellationToken) => service.ConfirmAsync(id, new AppointmentActionRequest(userId), cancellationToken);
    public Task<Appointment> CancelAppointment(int id, int userId, [Service] IAppointmentService service, CancellationToken cancellationToken) => service.CancelAsync(id, new AppointmentActionRequest(userId), cancellationToken);
    public Task<Appointment> RescheduleAppointment(int id, DateTime newDateTime, int userId, [Service] IAppointmentService service, CancellationToken cancellationToken) => service.RescheduleAsync(id, new RescheduleRequest(newDateTime, userId), cancellationToken);
    public Task<Appointment> MarkAppointmentCompleted(int id, [Service] IAppointmentService service, CancellationToken cancellationToken) => service.MarkCompletedAsync(id, cancellationToken);
    public Task<Appointment> MarkAppointmentNoShow(int id, [Service] IAppointmentService service, CancellationToken cancellationToken) => service.MarkNoShowAsync(id, cancellationToken);

    public Task<VisitNote> AddVisitNote(VisitNote input, [Service] IVisitNoteService service, CancellationToken cancellationToken) => service.AddAsync(input, cancellationToken);
}
