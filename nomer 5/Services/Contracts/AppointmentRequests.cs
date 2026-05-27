namespace nomer_5.Services.Contracts;

public record AppointmentActionRequest(int UserId);

public record RescheduleRequest(DateTime NewDateTime, int UserId);
