

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Entities;
namespace WepAPI.Src.Systems.Usuarios.Infrastructure.Database.EntityConfigurations
{
    
    /// <summary>
    /// Configuración de la entidad Roles de Usuario en la base de datos.
    /// Tabla intermedia entre los usuarios y roles del sistema de usuarios
    /// </summary>
    public class RolesUsuariosConfiguration : IEntityTypeConfiguration<RolesUsuariosEntity>
    {
        public void Configure(EntityTypeBuilder<RolesUsuariosEntity> builder)
        {
            builder.ToTable("roles_usuario");

            //Clave compuesta
            builder.HasKey(ru => new { ru.UsuarioId, ru.RolId });

            builder.HasOne(ru => ru.Usuario)
            .WithMany(u => u.RolesUsuarios)
            .HasForeignKey(ru => ru.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ru => ru.Rol)
            .WithMany(r => r.RolesUsuarios)
            .HasForeignKey(ru => ru.RolId)
            .OnDelete(DeleteBehavior.Cascade);

        }
    }
}