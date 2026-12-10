using gestor_tarea.Modules.People.Services;

namespace gestor_tarea.Modules.People;

public static class PeopleModule
{
    public static IServiceCollection AddPeopleModule(this IServiceCollection services)
    {
        services.AddScoped<PersonService>();
        return services;
    }
}