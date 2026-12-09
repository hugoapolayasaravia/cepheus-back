using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniCorridaConfiguration : IEntityTypeConfiguration<PlaniCorrida>
{
    public void Configure(EntityTypeBuilder<PlaniCorrida> builder)
    {
        builder.ToTable("pln_corrida", schema: "logistica");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
        builder.Property(x => x.PeriodCode).IsRequired().HasColumnType("char(6)");
        builder.Property(x => x.NumeroProceso).IsRequired().HasColumnType("char(4)");
        builder.Property(x => x.FechaCierre).HasColumnType("date");
        builder.Property(x => x.FactorColchon).HasPrecision(14, 4);
        builder.Property(x => x.Politica).HasConversion<string>().HasMaxLength(1);
        builder.Property(x => x.Estado).HasConversion<string>().HasMaxLength(12);
        builder.Property(x => x.ImporteTotalSugerido).HasPrecision(18, 4);
        builder.Property(x => x.Observacion).HasMaxLength(500);
        builder.Property(x => x.FiltroNombre).HasMaxLength(100);
        builder.Property(x => x.FiltroMetodo).HasMaxLength(50);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);

        builder.HasOne(x => x.Planta)
            .WithMany()
            .HasForeignKey(x => x.PlantaCode)
            .HasPrincipalKey(x => x.Code)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Filtro)
            .WithMany()
            .HasForeignKey(x => x.FiltroId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.PlantaCode, x.PeriodCode, x.NumeroProceso })
            .IsUnique()
            .HasDatabaseName("UX_pln_corrida_Proceso");
    }
}
