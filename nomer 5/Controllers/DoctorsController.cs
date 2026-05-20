using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Doctor>>> GetAll() => await context.Doctors.ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Doctor>> GetById(int id)
    {
        var item = await context.Doctors.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("by-specialty/{specialtyId:int}")]
    public async Task<ActionResult<IEnumerable<Doctor>>> GetBySpecialty(int specialtyId)
    {
        var doctors = await context.DoctorSpecialties
            .Where(ds => ds.SpecialtyId == specialtyId)
            .Select(ds => ds.Doctor!)
            .Distinct()
            .ToListAsync();

        return Ok(doctors);
    }

    [HttpGet("{id:int}/appointments")]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAppointments(int id)
    {
        if (!await context.Doctors.AnyAsync(d => d.Id == id)) return NotFound();

        var appointments = await context.Appointments
            .Where(a => a.DoctorId == id)
            .Include(a => a.Patient)
            .Include(a => a.MedicalService)
            .Include(a => a.Room)
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync();

        return Ok(appointments);
    }

    [HttpGet("{id:int}/schedule")]
    public async Task<ActionResult<IEnumerable<DoctorSchedule>>> GetScheduleForDate(int id, [FromQuery] DateOnly date)
    {
        if (!await context.Doctors.AnyAsync(d => d.Id == id)) return NotFound();

        var day = date.DayOfWeek;
        var schedule = await context.DoctorSchedules
            .Where(s => s.DoctorId == id && s.DayOfWeek == day)
            .ToListAsync();

        return Ok(schedule);
    }

    [HttpGet("{id:int}/free-slots")]
    public async Task<ActionResult<IEnumerable<TimeOnly>>> GetFreeSlots(int id, [FromQuery] DateOnly date)
    {
        if (!await context.Doctors.AnyAsync(d => d.Id == id)) return NotFound();

        var schedule = await context.DoctorSchedules
            .Where(s => s.DoctorId == id && s.DayOfWeek == date.DayOfWeek)
            .ToListAsync();

        if (schedule.Count == 0) return Ok(Array.Empty<TimeOnly>());

        var taken = await context.Appointments
            .Where(a => a.DoctorId == id && DateOnly.FromDateTime(a.ScheduledAt) == date)
            .Select(a => TimeOnly.FromDateTime(a.ScheduledAt))
            .ToListAsync();

        var slots = new List<TimeOnly>();
        foreach (var block in schedule)
        {
            var current = block.StartTime;
            while (current < block.EndTime)
            {
                if (!taken.Contains(current))
                {
                    slots.Add(current);
                }

                current = current.AddMinutes(30);
            }
        }

        return Ok(slots.Distinct().OrderBy(x => x));
    }

    [HttpPost]
    public async Task<ActionResult<Doctor>> Create(Doctor item)
    {
        context.Doctors.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Doctor item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.Doctors.AnyAsync(x => x.Id == id)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Doctors.FindAsync(id);
        if (item is null) return NotFound();

        context.Doctors.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
