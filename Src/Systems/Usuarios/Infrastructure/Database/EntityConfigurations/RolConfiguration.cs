

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WepAPI.Src.Usuarios.Features.Rol.Entities;

namespace WepAPI.Src.Systems.Usuarios.Infrastructure.Database.EntityConfigurations
{
    /// <summary>
    /// Configuración de la entidad Rol en la base de datos.
    /// </summary>
    public class RolConfiguration : IEntityTypeConfiguration<RolEntity>
    {
        public void Configure(EntityTypeBuilder<RolEntity> builder)
        {
            builder.ToTable("roles");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
            .UseIdentityColumn();

            builder.Property(u => u.Nombre)
            .IsRequired()
            .HasMaxLength(40);

            builder.Property(u => u.Descripcion)
            .HasMaxLength(40);

            builder.Property(u => u.EstaEliminado)
            .HasDefaultValue(false);

            builder.Property(u => u.FechaCreacion)
            .HasDefaultValueSql("CURRENT_DATE")
            .ValueGeneratedOnAdd();

        }
    }
};