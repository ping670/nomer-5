using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

public record AppointmentActionRequest(int UserId);
public record RescheduleRequest(DateTime NewDateTime, int UserId);

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAll() =>
        await context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Room)
            .Include(a => a.MedicalService)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Appointment>> GetById(int id)
    {
        var item = await context.Appointments
            .Include(a => a.VisitNotes)
            .FirstOrDefaultAsync(a => a.Id == id);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Appointment>> Create(Appointment item)
    {
        if (!await IsAppointmentReferencesValid(item))
        {
            return BadRequest("One or more referenced entities do not exist.");
        }

        context.Appointments.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Appointment item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.Appointments.AnyAsync(x => x.Id == id)) return NotFound();
        if (!await IsAppointmentReferencesValid(item)) return BadRequest("One or more referenced entities do not exist.");

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}/confirm")]
    public async Task<IActionResult> Confirm(int id, AppointmentActionRequest request)
    {
        var appointment = await context.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        appointment.Status = AppointmentStatus.Confirmed;
        appointment.ConfirmedByUserId = request.UserId;
        appointment.UpdatedByUserId = request.UserId;

        await context.SaveChangesAsync();
        return Ok(appointment);
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, AppointmentActionRequest request)
    {
        var appointment = await context.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CanceledByUserId = request.UserId;
        appointment.UpdatedByUserId = request.UserId;

        await context.SaveChangesAsync();
        return Ok(appointment);
    }

    [HttpPatch("{id:int}/reschedule")]
    public async Task<IActionResult> Reschedule(int id, RescheduleRequest request)
    {
        var appointment = await context.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        appointment.ScheduledAt = request.NewDateTime;
        appointment.UpdatedByUserId = request.UserId;
        appointment.Status = AppointmentStatus.Pending;

        await context.SaveChangesAsync();
        return Ok(appointment);
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> MarkCompleted(int id)
    {
        var appointment = await context.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        appointment.Status = AppointmentStatus.Completed;
        await context.SaveChangesAsync();
        return Ok(appointment);
    }

    [HttpPatch("{id:int}/noshow")]
    public async Task<IActionResult> MarkNoShow(int id)
    {
        var appointment = await context.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        appointment.Status = AppointmentStatus.NoShow;
        await context.SaveChangesAsync();
        return Ok(appointment);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Appointments.FindAsync(id);
        if (item is null) return NotFound();

        context.Appointments.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<bool> IsAppointmentReferencesValid(Appointment item)
    {
        return await context.Patients.AnyAsync(x => x.Id == item.PatientId)
            && await context.Doctors.AnyAsync(x => x.Id == item.DoctorId)
            && await context.Rooms.AnyAsync(x => x.Id == item.RoomId)
            && await context.MedicalServices.AnyAsync(x => x.Id == item.MedicalServiceId)
            && (item.CreatedByUserId is null || await context.Users.AnyAsync(x => x.Id == item.CreatedByUserId))
            && (item.UpdatedByUserId is null || await context.Users.AnyAsync(x => x.Id == item.UpdatedByUserId))
            && (item.ConfirmedByUserId is null || await context.Users.AnyAsync(x => x.Id == item.ConfirmedByUserId))
            && (item.CanceledByUserId is null || await context.Users.AnyAsync(x => x.Id == item.CanceledByUserId));
    }
}
