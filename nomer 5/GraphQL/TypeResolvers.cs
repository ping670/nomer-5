using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.GraphQL;

[ExtendObjectType<Appointment>]
public sealed class AppointmentResolvers
{
    public Task<Patient> Patient([Parent] Appointment appointment, [Service] IPatientService service, CancellationToken cancellationToken) =>
        service.GetByIdAsync(appointment.PatientId, cancellationToken);

    public Task<Doctor> Doctor([Parent] Appointment appointment, [Service] IDoctorService service, CancellationToken cancellationToken) =>
        service.GetByIdAsync(appointment.DoctorId, cancellationToken);

    public Task<Room> Room([Parent] Appointment appointment, [Service] IRoomService service, CancellationToken cancellationToken) =>
        service.GetByIdAsync(appointment.RoomId, cancellationToken);

    public Task<MedicalService> MedicalService([Parent] Appointment appointment, [Service] IMedicalServiceService service, CancellationToken cancellationToken) =>
        service.GetByIdAsync(appointment.MedicalServiceId, cancellationToken);
}
