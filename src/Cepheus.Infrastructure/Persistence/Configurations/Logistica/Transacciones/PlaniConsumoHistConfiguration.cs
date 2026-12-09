using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniConsumoHistConfiguration : IEntityTypeConfiguration<PlaniConsumoHist>
{
    public void Configure(EntityTypeBuilder<PlaniConsumoHist> builder)
    {
        builder.ToTable("pln_consumo_hist", schema: "logistica");

        builder.HasKey(x => new { x.PlantaCode, x.ArticuloCode, x.PeriodCode });
        builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
        builder.Property(x => x.ArticuloCode).IsRequired().HasColumnType("char(7)");
        builder.Property(x => x.PeriodCode).IsRequired().HasColumnType("char(6)");
        builder.Property(x => x.Consumo).HasPrecision(14, 4);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);

        builder.HasOne(x => x.Articulo)
            .WithMany()
            .HasForeignKey(x => x.ArticuloCode)
            .HasPrincipalKey(x => x.Code)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
