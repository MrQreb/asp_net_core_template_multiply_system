using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Wep.Features.Rol.Entities;
using WepAPI.Src.Wep.Features.RolesUsuarios.Entities;
using WepAPI.Src.Systems.Wep.Infrastructure.Database.EntityConfigurations;
namespace WepAPI.Src.Wep.Infrastructure.Database;

/// <summary>
/// Contexto de base de datos que representa las tablas de la aplicación.
/// </summary>
/// <typeparam name="WepContext"></typeparam>
public class WepDbContext(DbContextOptions<WepDbContext> options) : DbContext(options)
{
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
        modelBuilder.ApplyConfiguration(new RolesUsuariosConfiguration());
        modelBuilder.ApplyConfiguration(new RolConfiguration()); 
        base.OnModelCreating(modelBuilder);
    }
}