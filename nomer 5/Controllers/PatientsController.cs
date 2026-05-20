using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Patient>>> GetAll() => await context.Patients.ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Patient>> GetById(int id)
    {
        var item = await context.Patients.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("{id:int}/appointments")]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAppointments(int id)
    {
        if (!await context.Patients.AnyAsync(x => x.Id == id)) return NotFound();

        var appointments = await context.Appointments
            .Where(a => a.PatientId == id)
            .Include(a => a.Doctor)
            .Include(a => a.MedicalService)
            .Include(a => a.Room)
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync();

        return Ok(appointments);
    }

    [HttpGet("{id:int}/visit-history")]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetVisitHistory(int id)
    {
        if (!await context.Patients.AnyAsync(x => x.Id == id)) return NotFound();

        var history = await context.Appointments
            .Where(a => a.PatientId == id && (a.Status == AppointmentStatus.Completed || a.Status == AppointmentStatus.NoShow))
            .Include(a => a.VisitNotes)
            .OrderByDescending(a => a.ScheduledAt)
            .ToListAsync();

        return Ok(history);
    }

    [HttpPost]
    public async Task<ActionResult<Patient>> Create(Patient item)
    {
        context.Patients.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Patient item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.Patients.AnyAsync(x => x.Id == id)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Patients.FindAsync(id);
        if (item is null) return NotFound();

        context.Patients.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
