using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;

namespace WepAPI.Src.Systems.Usuarios.Infrastructure.Database.EntityConfigurations
{
    /// <summary>
    /// Configuración de la entidad User en la base de datos.
    /// </summary>
    public class UsuarioConfiguration : IEntityTypeConfiguration<UsuarioEntity>
    {
        /// <summary>
        /// Configura la estructura de la tabla, columnas, índices y restricciones
        /// para la entidad User.
        /// </summary>
        /// <param name="builder">Constructor de la entidad User.</param>
        public void Configure(EntityTypeBuilder<UsuarioEntity> builder)
        {
            builder.ToTable("usuarios");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .UseIdentityColumn();

            builder.Property(u => u.NombreCompleto)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Usuario)
              .IsRequired()
              .HasMaxLength(100);

            builder.HasIndex(u => u.Usuario)
              .IsUnique();

            builder.Property(u => u.Contrasena)
             .IsRequired()
             .HasMaxLength(50);

            builder.Property(u => u.Correo)
                .HasMaxLength(150);

            builder.Property(u => u.Turno)
                .IsRequired();

            builder.Property(u => u.UrlImagen);    

            builder.Property(u => u.EstaActivo)
                .HasDefaultValue(true);

            builder.Property(u => u.EstaEliminado)
            .HasDefaultValue(false);

            builder.Property(u => u.FechaCreacion)
                .HasDefaultValueSql("CURRENT_DATE")
                .ValueGeneratedOnAdd();

            builder.Property(u => u.FechaModificacion);

            //Relaciones
            builder.HasOne(u => u.Planta)
            .WithMany(p => p.Usuarios)
            .HasForeignKey(u => u.PlantaId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
