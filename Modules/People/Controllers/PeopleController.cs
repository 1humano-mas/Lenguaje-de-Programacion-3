using Microsoft.AspNetCore.Mvc;
using gestor_tarea.Modules.People.Dtos;
using gestor_tarea.Modules.People.Services;

namespace gestor_tarea.Modules.People.Controllers;

[ApiController]
[Route("api/personas")]
public class PeopleController : ControllerBase
{
    private readonly PersonService _service;

    public PeopleController(PersonService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetByUuid(Guid uuid)
    {
        var person = await _service.GetByUuidAsync(uuid);
        if (person is null) return NotFound(new { mensaje = "Persona no encontrada." });
        return Ok(person);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePersonDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Correo))
            return BadRequest(new { mensaje = "El nombre y el correo son obligatorios." });

        if (await _service.EmailExistsAsync(dto.Correo.Trim()))
            return Conflict(new { mensaje = "Ya existe una persona registrada con ese correo." });

        var created = await _service.CreateAsync(dto);
        return Created($"/api/personas/{created.Uuid}", created);
    }

    [HttpPatch("{uuid:guid}")]
    public async Task<IActionResult> UpdatePartial(Guid uuid, [FromBody] PatchPersonDto dto)
    {
        if (dto.Nombre == null && dto.Correo == null && !dto.Activo.HasValue)
            return BadRequest(new { mensaje = "Debe proporcionar al menos un campo para actualizar." });

        if (!string.IsNullOrWhiteSpace(dto.Correo) && await _service.EmailExistsAsync(dto.Correo.Trim(), uuid))
            return Conflict(new { mensaje = "Ya existe otra persona registrada con ese correo." });

        var updated = await _service.UpdatePartialAsync(uuid, dto);
        if (updated is null) return NotFound(new { mensaje = "Persona no encontrada." });

        return Ok(updated);
    }

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Delete(Guid uuid)
    {
        var deleted = await _service.DeleteAsync(uuid);
        if (!deleted) return NotFound(new { mensaje = "Persona no encontrada para eliminar." });

        return Ok(new { mensaje = "Persona eliminada correctamente." });
    }
}