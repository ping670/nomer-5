namespace nomer_5.SignalR;

public static class HubEvents
{
    public const string AppointmentCreated = "appointment.created";
    public const string AppointmentConfirmed = "appointment.confirmed";
    public const string AppointmentCanceled = "appointment.canceled";
    public const string AppointmentRescheduled = "appointment.rescheduled";
    public const string AppointmentCompleted = "appointment.completed";
    public const string AppointmentNoShow = "appointment.noshow";
    public const string ScheduleBlocked = "schedule.blocked";
    public const string DoctorDeactivated = "doctor.deactivated";
    public const string RoomDeactivated = "room.deactivated";
}
