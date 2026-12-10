using Microsoft.EntityFrameworkCore;
using gestor_tarea.Modules.People.Entities;
using gestor_tarea.Modules.Tasks.Entities;

namespace gestor_tarea.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<TaskItem> Tareas => Set<TaskItem>();
    public DbSet<TareaPersona> TareaPersonas => Set<TareaPersona>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("personas");
            entity.HasKey(p => p.Uuid);
            entity.Property(p => p.Uuid).HasColumnName("uuid");
            entity.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(120).IsRequired();
            entity.Property(p => p.Correo).HasColumnName("correo").HasMaxLength(150).IsRequired();
            entity.Property(p => p.Activo).HasColumnName("activo");
            entity.HasIndex(p => p.Correo).IsUnique();
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("tareas");
            entity.HasKey(t => t.Uuid);
            entity.Property(t => t.Uuid).HasColumnName("uuid");
            entity.Property(t => t.Titulo).HasColumnName("titulo").HasMaxLength(150).IsRequired();
            entity.Property(t => t.Descripcion).HasColumnName("descripcion").IsRequired();
            entity.Property(t => t.Estado).HasColumnName("estado").HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<TareaPersona>(entity =>
        {
            entity.ToTable("tarea_personas");
            entity.HasKey(tp => new { tp.TareaUuid, tp.PersonaUuid });

            entity.Property(tp => tp.TareaUuid).HasColumnName("tarea_uuid");
            entity.Property(tp => tp.PersonaUuid).HasColumnName("persona_uuid");

            entity.HasOne(tp => tp.Tarea)
                  .WithMany(t => t.TareaPersonas)
                  .HasForeignKey(tp => tp.TareaUuid)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tp => tp.Persona)
                  .WithMany(p => p.TareaPersonas)
                  .HasForeignKey(tp => tp.PersonaUuid)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
