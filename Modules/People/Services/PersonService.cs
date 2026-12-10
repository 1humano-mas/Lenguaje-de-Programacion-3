using Microsoft.EntityFrameworkCore;
using gestor_tarea.Data;
using gestor_tarea.Modules.People.Dtos;
using gestor_tarea.Modules.People.Entities;

namespace gestor_tarea.Modules.People.Services;

public class PersonService
{
    private readonly AppDbContext _context;

    public PersonService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Persona>> GetAllAsync() =>
        await _context.Personas.AsNoTracking().ToListAsync();

    public async Task<Persona?> GetByUuidAsync(Guid uuid) =>
        await _context.Personas.AsNoTracking().FirstOrDefaultAsync(p => p.Uuid == uuid);

    public async Task<bool> EmailExistsAsync(string correo, Guid? excludeUuid = null) =>
        await _context.Personas.AnyAsync(p => p.Correo == correo && (!excludeUuid.HasValue || p.Uuid != excludeUuid.Value));

    public async Task<Persona> CreateAsync(CreatePersonDto dto)
    {
        var person = new Persona
        {
            Uuid = Guid.NewGuid(),
            Nombre = dto.Nombre.Trim(),
            Correo = dto.Correo.Trim(),
            Activo = dto.Activo ?? true
        };

        _context.Personas.Add(person);
        await _context.SaveChangesAsync();
        return person;
    }

    public async Task<Persona?> UpdatePartialAsync(Guid uuid, PatchPersonDto dto)
    {
        var person = await _context.Personas.FirstOrDefaultAsync(p => p.Uuid == uuid);
        if (person is null) return null;

        if (!string.IsNullOrWhiteSpace(dto.Nombre))
            person.Nombre = dto.Nombre.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Correo))
            person.Correo = dto.Correo.Trim();

        if (dto.Activo.HasValue)
            person.Activo = dto.Activo.Value;

        await _context.SaveChangesAsync();
        return person;
    }

    public async Task<bool> DeleteAsync(Guid uuid)
    {
        var person = await _context.Personas.FirstOrDefaultAsync(p => p.Uuid == uuid);
        if (person is null) return false;

        _context.Personas.Remove(person);
        await _context.SaveChangesAsync();
        return true;
    }
}