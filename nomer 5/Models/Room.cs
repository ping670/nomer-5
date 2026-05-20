namespace nomer_5.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Floor { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
