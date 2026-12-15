using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public sealed class ValeMaquinaConfiguration : IEntityTypeConfiguration<ValeMaquina>
{
    public void Configure(EntityTypeBuilder<ValeMaquina> builder)
    {
        builder.ToTable("ValeMaquinas", "logistica");

        // PK legacy: (Codigo_Pla, Codigo_Val, Codigo_Maq).
        builder.HasKey(x => new { x.PlantaCode, x.ValeCode, x.MaquinaCode });

        builder.Property(x => x.PlantaCode).HasColumnType("char(2)").IsRequired();
        builder.Property(x => x.ValeCode).HasColumnType("char(7)").IsRequired();
        builder.Property(x => x.MaquinaCode).HasColumnType("char(4)").IsRequired();

        builder.HasOne(x => x.Vale)
            .WithMany()
            .HasForeignKey(x => new { x.PlantaCode, x.ValeCode })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Maquina)
            .WithMany()
            .HasForeignKey(x => x.MaquinaCode)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.FechaProceso).HasColumnType("date").IsRequired();
        builder.Property(x => x.Cantidad).HasColumnType("decimal(12,2)").IsRequired();
        builder.Property(x => x.Hora).HasMaxLength(5).IsRequired();
        builder.Property(x => x.Estado).HasConversion<int>().IsRequired();

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);

        // Pendiente por máquina y almacén (Logi_sp_Consulta_Pendiente_Maquinas).
        builder.HasIndex(x => new { x.PlantaCode, x.MaquinaCode, x.Estado });
    }
}
