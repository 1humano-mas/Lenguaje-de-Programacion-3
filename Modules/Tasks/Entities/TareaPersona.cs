using gestor_tarea.Modules.People.Entities;

namespace gestor_tarea.Modules.Tasks.Entities;

public class TareaPersona
{
    public Guid TareaUuid { get; set; }
    public TaskItem Tarea { get; set; } = null!;

    public Guid PersonaUuid { get; set; }
    public Persona Persona { get; set; } = null!;
}
