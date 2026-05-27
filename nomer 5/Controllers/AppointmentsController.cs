using Microsoft.AspNetCore.Mvc;
using nomer_5.Models;
using nomer_5.Services;
using nomer_5.Services.Contracts;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(IAppointmentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Appointment>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<Appointment>> Create(Appointment item)
    {
        await service.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPatch("{id:int}/confirm")]
    public async Task<IActionResult> Confirm(int id, AppointmentActionRequest request) => Ok(await service.ConfirmAsync(id, request));

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, AppointmentActionRequest request) => Ok(await service.CancelAsync(id, request));

    [HttpPatch("{id:int}/reschedule")]
    public async Task<IActionResult> Reschedule(int id, RescheduleRequest request) => Ok(await service.RescheduleAsync(id, request));

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> MarkCompleted(int id) => Ok(await service.MarkCompletedAsync(id));

    [HttpPatch("{id:int}/noshow")]
    public async Task<IActionResult> MarkNoShow(int id) => Ok(await service.MarkNoShowAsync(id));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
