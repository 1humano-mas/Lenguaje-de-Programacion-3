
# Gestor de Tareas y Personas (`gestor_tarea`)

API RESTful desarrollada con **.NET 10 (ASP.NET Core)** y **Entity Framework Core** sobre **PostgreSQL**, organizada bajo una arquitectura modular por dominios (`People` y `Tasks`)[span_4](start_span)[span_4](end_span)[span_5](start_span)[span_5](end_span)[span_6](start_span)[span_6](end_span).

---

## Arquitectura del Proyecto

La aplicación separa la configuración de base de datos (`Data`) de los módulos funcionales (`Modules`), ubicados en la raíz del proyecto junto a `Program.cs` y `appsettings.json`[span_7](start_span)[span_7](end_span)[span_8](start_span)[span_8](end_span)[span_9](start_span)[span_9](end_span).

```text
gestor_tarea/
├── Data/
│   └── AppDbContext.cs
├── Modules/
│   ├── People/
│   │   ├── Controllers/
│   │   │   └── PeopleController.cs
│   │   ├── Dtos/
│   │   │   └── PersonDtos.cs
│   │   ├── Entities/
│   │   │   └── Persona.cs
│   │   ├── Services/
│   │   │   └── PersonService.cs
│   │   └── PeopleModule.cs
│   └── Tasks/
│       ├── Controllers/
│       ├── Dtos/
│       ├── Entities/
│       │   └── TaskItem.cs
│       ├── Services/
│       └── TasksModule.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
├── docker-compose.yml
├── gestor_tarea.csproj
├── gestor_tarea.http
├── init.sql
└── Program.cs

Tecnologías Utilizadas
 * Runtime / Framework: .NET 10 / ASP.NET Core Web API
 * ORM: Entity Framework Core con proveedor PostgreSQL (Npgsql.EntityFrameworkCore.PostgreSQL)
 * Base de Datos: PostgreSQL (contenedorizada con Docker / docker-compose.yml)
 * Pruebas de API: Thunder Client (VS Code) / archivo .http / curl
Modelo de Datos y Relaciones
1. Entidad Persona (Modules/People/Entities/Persona.cs)
 * Uuid (Guid): Identificador único de la persona.
 * Nombre (string): Nombre completo.
 * Correo (string): Correo electrónico.
 * Activo (bool): Estado activo/inactivo (por defecto true).
 * Tareas (ICollection<TaskItem>): Colección de navegación marcada con [JsonIgnore] para evitar ciclos en la serialización JSON.
2. Entidad TaskItem (Modules/Tasks/Entities/TaskItem.cs)
 * Uuid (Guid): Identificador único de la tarea.
 * Titulo (string): Título de la tarea.
 * Descripcion (string): Descripción detallada.
 * Estado (string): Estado de la tarea (por defecto "Pendiente").
 * PersonaUuid (Guid?): Clave foránea opcional hacia Persona.
 * Persona (Persona?): Propiedad de navegación hacia la persona asignada.
Configuración y Ejecución
1. Levantar la base de datos con Docker
Desde la raíz del proyecto (gestor_tarea):
docker compose up -d

2. Verificar cadena de conexión
Revisa que DefaultConnection en appsettings.json o appsettings.Development.json apunte a tu instancia de PostgreSQL configurada en docker-compose.yml e init.sql.
3. Compilar y ejecutar la API
dotnet run

La aplicación iniciará según la configuración de Properties/launchSettings.json (por ejemplo, en http://localhost:5029).
Endpoints Disponibles
Módulo de Personas (/api/personas)
| Método | Ruta | Descripción | Respuesta esperada |
|---|---|---|---|
| GET | /api/personas | Lista todas las personas | 200 OK |
| GET | /api/personas/{uuid} | Obtiene una persona por su Uuid | 200 OK / 404 Not Found |
| POST | /api/personas | Crea una nueva persona | 201 Created / 400 / 409 |
| PATCH | /api/personas/{uuid} | Actualiza parcialmente una persona | 200 OK / 400 / 404 / 409 |
| DELETE | /api/personas/{uuid} | Elimina una persona por su Uuid | 200 OK / 404 Not Found |
Módulo de Tareas (/api/Tareas)
| Método | Ruta | Descripción | Respuesta esperada |
|---|---|---|---|
| GET | /api/Tareas | Lista las tareas registradas (incluyendo personaUuid y persona) | 200 OK |
Ejemplos de Prueba (Thunder Client / REST Client / cURL)
Asumiendo la URL base http://localhost:5029:
Crear persona (POST)
POST http://localhost:5029/api/personas
Content-Type: application/json

{
  "nombre": "Juan Pérez",
  "correo": "juan.perez@correo.com",
  "activo": true
}

Listar personas (GET)
GET http://localhost:5029/api/personas

Actualizar persona parcialmente (PATCH)
PATCH http://localhost:5029/api/personas/{uuid}
Content-Type: application/json

{
  "nombre": "Juan Pérez Actualizado",
  "activo": false
}

Eliminar persona (DELETE)
DELETE http://localhost:5029/api/personas/{uuid}

Listar tareas (GET)
GET http://localhost:5029/api/Tareas

Notas de Solución de Problemas
 * Error CS1061 en AppDbContext.cs por PersonaUuid o Persona: Verifica que TaskItem.cs incluya public Guid? PersonaUuid { get; set; } y public Persona? Persona { get; set; } con el using gestor_tarea.Modules.People.Entities;.
 * Advertencias NU1902 / NU1903 de System.Security.Cryptography.Pkcs: Son avisos de vulnerabilidad en un paquete transitivo y no impiden la compilación ni la ejecución del proyecto.
 * Problemas al abrir Postman: Puedes ejecutar las pruebas directamente desde Thunder Client en VS Code o mediante peticiones HTTP/cURL contra http://localhost:5029.

---

