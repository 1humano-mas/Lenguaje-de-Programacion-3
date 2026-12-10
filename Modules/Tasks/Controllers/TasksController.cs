using Microsoft.AspNetCore.Mvc;
using gestor_tarea.Modules.Tasks.Dtos;
using gestor_tarea.Modules.Tasks.Services;

namespace gestor_tarea.Modules.Tasks.Controllers;

[ApiController]
[Route("api/tareas")]
public class TasksController : ControllerBase
{
    private readonly TaskService _service;

    public TasksController(TaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetByUuid(Guid uuid)
    {
        var task = await _service.GetByUuidAsync(uuid);
        if (task is null) return NotFound(new { mensaje = "Tarea no encontrada." });
        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Descripcion))
            return BadRequest(new { mensaje = "El título y la descripción son obligatorios." });

        if (dto.PersonasUuids is { Count: > 0 })
        {
            var missing = await _service.GetMissingPersonasAsync(dto.PersonasUuids);
            if (missing.Count > 0)
                return NotFound(new { mensaje = "Una o más personas asignadas no existen.", personasNoEncontradas = missing });
        }

        var createdTask = await _service.CreateAsync(dto);
        var createdUuid = createdTask.GetType().GetProperty("Uuid")?.GetValue(createdTask);
        return Created($"/api/tareas/{createdUuid}", createdTask);
    }

    [HttpPatch("{uuid:guid}")]
    public async Task<IActionResult> UpdatePartial(Guid uuid, [FromBody] PatchTaskDto dto)
    {
        if (dto.Titulo == null && dto.Descripcion == null && dto.Estado == null && dto.PersonasUuids == null)
            return BadRequest(new { mensaje = "Debe proporcionar al menos un campo para actualizar." });

        if (dto.PersonasUuids is { Count: > 0 })
        {
            var missing = await _service.GetMissingPersonasAsync(dto.PersonasUuids);
            if (missing.Count > 0)
                return NotFound(new { mensaje = "Una o más personas asignadas no existen.", personasNoEncontradas = missing });
        }

        var updatedTask = await _service.UpdatePartialAsync(uuid, dto);
        if (updatedTask is null) return NotFound(new { mensaje = "Tarea no encontrada." });

        return Ok(updatedTask);
    }

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Delete(Guid uuid)
    {
        var deleted = await _service.DeleteAsync(uuid);
        if (!deleted) return NotFound(new { mensaje = "Tarea no encontrada para eliminar." });

        return Ok(new { mensaje = "Tarea eliminada correctamente." });
    }
}
