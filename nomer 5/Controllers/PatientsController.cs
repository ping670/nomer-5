using Microsoft.AspNetCore.Mvc;
using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Patient>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Patient>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpGet("{id:int}/appointments")]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAppointments(int id)
    {
        return Ok(await service.GetAppointmentsAsync(id));
    }

    [HttpGet("{id:int}/visit-history")]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetVisitHistory(int id)
    {
        return Ok(await service.GetVisitHistoryAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<Patient>> Create(Patient item)
    {
        await service.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Patient item)
    {
        await service.UpdateAsync(id, item);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeactivateAsync(id);
        return NoContent();
    }
}
