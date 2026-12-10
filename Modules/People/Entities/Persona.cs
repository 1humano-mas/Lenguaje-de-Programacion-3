using System.Text.Json.Serialization;
using gestor_tarea.Modules.Tasks.Entities;

namespace gestor_tarea.Modules.People.Entities;

public class Persona
{
    public Guid Uuid { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    [JsonIgnore]
    public ICollection<TareaPersona> TareaPersonas { get; set; } = new List<TareaPersona>();
}
