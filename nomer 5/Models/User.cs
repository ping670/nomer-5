namespace nomer_5.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public ICollection<Appointment> CreatedAppointments { get; set; } = new List<Appointment>();
    public ICollection<Appointment> UpdatedAppointments { get; set; } = new List<Appointment>();
    public ICollection<Appointment> ConfirmedAppointments { get; set; } = new List<Appointment>();
    public ICollection<Appointment> CanceledAppointments { get; set; } = new List<Appointment>();
    public ICollection<VisitNote> VisitNotes { get; set; } = new List<VisitNote>();
}
