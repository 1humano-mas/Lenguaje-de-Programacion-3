using Microsoft.EntityFrameworkCore;
using gestor_tarea.Data;
using gestor_tarea.Modules.People;
using gestor_tarea.Modules.Tasks;

var builder = WebApplication.CreateBuilder(args);

// Configurar PostgreSQL con Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Habilitar Controladores y registrar Módulos
builder.Services.AddControllers();
builder.Services.AddPeopleModule();
builder.Services.AddTasksModule();

var app = builder.Build();

app.MapControllers();

app.Run();