using Microsoft.EntityFrameworkCore;
using gestor_tarea.Data;
using gestor_tarea.Modules.Tasks.Dtos;
using gestor_tarea.Modules.Tasks.Entities;

namespace gestor_tarea.Modules.Tasks.Services;

public class TaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<object>> GetAllAsync()
    {
        var tareas = await _context.Tareas
            .AsNoTracking()
            .Include(t => t.TareaPersonas)
                .ThenInclude(tp => tp.Persona)
            .ToListAsync();

        return tareas.Select(MapToResponse);
    }

    public async Task<object?> GetByUuidAsync(Guid uuid)
    {
        var task = await _context.Tareas
            .AsNoTracking()
            .Include(t => t.TareaPersonas)
                .ThenInclude(tp => tp.Persona)
            .FirstOrDefaultAsync(t => t.Uuid == uuid);

        return task is null ? null : MapToResponse(task);
    }

    public async Task<List<Guid>> GetMissingPersonasAsync(IEnumerable<Guid> personasUuids)
    {
        var distinctUuids = personasUuids.Distinct().ToList();
        var existingUuids = await _context.Personas
            .Where(p => distinctUuids.Contains(p.Uuid))
            .Select(p => p.Uuid)
            .ToListAsync();

        return distinctUuids.Except(existingUuids).ToList();
    }

    public async Task<object> CreateAsync(CreateTaskDto dto)
    {
        var newTask = new TaskItem
        {
            Uuid = Guid.NewGuid(),
            Titulo = dto.Titulo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Pendiente" : dto.Estado.Trim()
        };

        if (dto.PersonasUuids is { Count: > 0 })
        {
            foreach (var personaUuid in dto.PersonasUuids.Distinct())
            {
                newTask.TareaPersonas.Add(new TareaPersona
                {
                    TareaUuid = newTask.Uuid,
                    PersonaUuid = personaUuid
                });
            }
        }

        _context.Tareas.Add(newTask);
        await _context.SaveChangesAsync();

        return (await GetByUuidAsync(newTask.Uuid))!;
    }

    public async Task<object?> UpdatePartialAsync(Guid uuid, PatchTaskDto dto)
    {
        var task = await _context.Tareas
            .Include(t => t.TareaPersonas)
            .FirstOrDefaultAsync(t => t.Uuid == uuid);

        if (task is null) return null;

        if (!string.IsNullOrWhiteSpace(dto.Titulo))
            task.Titulo = dto.Titulo.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Descripcion))
            task.Descripcion = dto.Descripcion.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Estado))
            task.Estado = dto.Estado.Trim();

        if (dto.PersonasUuids is not null)
        {
            task.TareaPersonas.Clear();
            foreach (var personaUuid in dto.PersonasUuids.Distinct())
            {
                task.TareaPersonas.Add(new TareaPersona
                {
                    TareaUuid = task.Uuid,
                    PersonaUuid = personaUuid
                });
            }
        }

        await _context.SaveChangesAsync();
        return await GetByUuidAsync(uuid);
    }

    public async Task<bool> DeleteAsync(Guid uuid)
    {
        var task = await _context.Tareas.FirstOrDefaultAsync(t => t.Uuid == uuid);
        if (task is null) return false;

        _context.Tareas.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    private static object MapToResponse(TaskItem task) => new
    {
        task.Uuid,
        task.Titulo,
        task.Descripcion,
        task.Estado,
        personas = task.TareaPersonas.Select(tp => new
        {
            tp.Persona.Uuid,
            tp.Persona.Nombre,
            tp.Persona.Correo,
            tp.Persona.Activo
        })
    };
}
