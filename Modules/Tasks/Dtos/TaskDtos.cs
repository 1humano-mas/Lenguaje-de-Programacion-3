namespace gestor_tarea.Modules.Tasks.Dtos;

public record CreateTaskDto(
    string Titulo,
    string Descripcion,
    string? Estado,
    List<Guid>? PersonasUuids
);

public record PatchTaskDto(
    string? Titulo,
    string? Descripcion,
    string? Estado,
    List<Guid>? PersonasUuids
);
