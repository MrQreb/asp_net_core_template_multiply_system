using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WepAPI.Src.Systems.Usuarios.Modules.Planta.Entities;
namespace WepAPI.Src.Systems.Usuarios.Infrastructure.Database.EntityConfigurations;
/// <summary>
/// Configuración de la entidad User en la base de datos.
/// </summary>
public class PlantaConfiguration : IEntityTypeConfiguration<PlantaEntity>
{

    /// <summary>
    /// Configura la estructura de la tabla, columnas, índices y restricciones
    /// para la entidad User.
    /// </summary>
    /// <param name="builder">Constructor de la entidad User.</param>
    public void Configure(EntityTypeBuilder<PlantaEntity> builder)
    {
        builder.ToTable("plantas");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .UseIdentityColumn();

        builder.Property(u => u.Nombre)
            .IsRequired()
            .HasMaxLength(75);

        builder.Property(u => u.EstaEliminado)
        .HasDefaultValue(false);

        builder.Property(u => u.FechaCreacion)
            .HasDefaultValueSql("CURRENT_DATE")
            .ValueGeneratedOnAdd();

    }
}