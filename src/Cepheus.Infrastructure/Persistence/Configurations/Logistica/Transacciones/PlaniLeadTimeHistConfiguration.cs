using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniLeadTimeHistConfiguration : IEntityTypeConfiguration<PlaniLeadTimeHist>
{
    public void Configure(EntityTypeBuilder<PlaniLeadTimeHist> builder)
    {
        builder.ToTable("pln_lead_time_hist", schema: "logistica");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
        builder.Property(x => x.ArticuloCode).IsRequired().HasColumnType("char(7)");
        builder.Property(x => x.OrdenCompraCode).IsRequired().HasMaxLength(10);
        builder.Property(x => x.CantidadComprada).HasPrecision(14, 4);
        builder.Property(x => x.CantidadRecibida).HasPrecision(14, 4);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);

        builder.HasOne(x => x.Articulo)
            .WithMany()
            .HasForeignKey(x => x.ArticuloCode)
            .HasPrincipalKey(x => x.Code)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PlantaCode, x.ArticuloCode })
            .HasDatabaseName("IX_pln_lead_time_hist_Articulo");
    }
}
