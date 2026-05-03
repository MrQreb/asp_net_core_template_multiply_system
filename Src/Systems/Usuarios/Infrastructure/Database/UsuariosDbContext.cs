using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Systems.Usuarios.Infrastructure.Database.EntityConfigurations;
using WepAPI.Src.Systems.Usuarios.Modules.Planta.Entities;
using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Usuarios.Features.Rol.Entities;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Entities;

namespace WepAPI.Src.Usuarios.Infrastructure.Database;

/// <summary>
/// Contexto de base de datos que representa las tablas de la aplicación.
/// </summary>
/// <typeparam name="UsuariosContext"></typeparam>
public class UsuariosDbContext(DbContextOptions<UsuariosDbContext> options) : DbContext(options)
{

    /// <summary>
    /// Tabla de usuarios.
    /// </summary>
    public DbSet<UsuarioEntity> Usuarios => Set<UsuarioEntity>();


    /// <summary>
    /// Tabla de las plantas.
    /// </summary>
    public DbSet<PlantaEntity> Plantas => Set<PlantaEntity>();


    /// <summary>
    /// Tabla de los roles.
    /// </summary>
    public DbSet<RolEntity> Roles => Set<RolEntity>();

    /// <summary>
    /// Tabla intermedia
    /// </summary>
    public DbSet<RolesUsuariosEntity> RolesUsuarios => Set<RolesUsuariosEntity>();


    /// <summary>
    /// Configura las entidades y sus relaciones.
    /// </summary>
    /// <param name="modelBuilder">Constructor de modelos de Entity Framework.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {   
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        modelBuilder.ApplyConfiguration(new PlantaConfiguration());
        modelBuilder.ApplyConfiguration(new RolesUsuariosConfiguration());
        modelBuilder.ApplyConfiguration(new RolConfiguration());
        base.OnModelCreating(modelBuilder);

    }
}