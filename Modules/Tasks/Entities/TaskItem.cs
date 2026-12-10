namespace gestor_tarea.Modules.Tasks.Entities;

public class TaskItem
{
    public Guid Uuid { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Estado { get; set; } = "Pendiente";

    public ICollection<TareaPersona> TareaPersonas { get; set; } = new List<TareaPersona>();
}
