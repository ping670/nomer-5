using Microsoft.AspNetCore.Mvc;
using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitNotesController(IVisitNoteService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VisitNote>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VisitNote>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<VisitNote>> Create(VisitNote item)
    {
        await service.AddAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
}
