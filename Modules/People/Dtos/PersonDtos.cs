namespace gestor_tarea.Modules.People.Dtos;

public record CreatePersonDto(
    string Nombre,
    string Correo,
    bool? Activo
);

public record PatchPersonDto(
    string? Nombre,
    string? Correo,
    bool? Activo
);