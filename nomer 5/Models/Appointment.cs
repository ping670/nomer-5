namespace nomer_5.Models;

public class Appointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    public int MedicalServiceId { get; set; }
    public MedicalService? MedicalService { get; set; }

    public DateTime ScheduledAt { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    public int? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public int? UpdatedByUserId { get; set; }
    public User? UpdatedByUser { get; set; }

    public int? ConfirmedByUserId { get; set; }
    public User? ConfirmedByUser { get; set; }

    public int? CanceledByUserId { get; set; }
    public User? CanceledByUser { get; set; }

    public ICollection<VisitNote> VisitNotes { get; set; } = new List<VisitNote>();
}
