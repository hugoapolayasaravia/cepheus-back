using Cepheus.Domain.Mantenimiento.Maestros;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Mantenimiento.Maestros;

public sealed class MaquinaPlantaConfiguration : IEntityTypeConfiguration<MaquinaPlanta>
{
    public void Configure(EntityTypeBuilder<MaquinaPlanta> builder)
    {
        builder.ToTable("MaquinasPlanta", "mantenimiento");

        builder.HasKey(x => new { x.PlantaCode, x.MaquinaCode });

        builder.Property(x => x.PlantaCode).HasColumnType("char(2)").IsRequired();
        builder.Property(x => x.MaquinaCode).HasColumnType("char(4)").IsRequired();

        builder.HasOne(x => x.Maquina)
            .WithMany()
            .HasForeignKey(x => x.MaquinaCode)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.Cantidad).HasColumnType("decimal(12,2)").IsRequired();

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);
    }
}
