using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniArticuloParamConfiguration : IEntityTypeConfiguration<PlaniArticuloParam>
{
    public void Configure(EntityTypeBuilder<PlaniArticuloParam> builder)
    {
        builder.ToTable("pln_articulo_param", schema: "logistica");

        builder.HasKey(x => new { x.PlantaCode, x.ArticuloCode });
        builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
        builder.Property(x => x.ArticuloCode).IsRequired().HasColumnType("char(7)");
        builder.Property(x => x.DescripcionArticulo).HasMaxLength(150);
        builder.Property(x => x.UnidadCode).HasMaxLength(2);
        builder.Property(x => x.SubFamiliaCode).HasMaxLength(4);
        builder.Property(x => x.Metodo).HasConversion<string>().HasMaxLength(3);
        builder.Property(x => x.TipoArticuloCode).HasMaxLength(3);
        builder.Property(x => x.Abc).HasConversion<string>().HasMaxLength(1);
        builder.Property(x => x.FabricanteCode).HasMaxLength(20);
        builder.Property(x => x.ProveedorCode).HasMaxLength(6);
        builder.Property(x => x.PlanificadorCode).HasMaxLength(30);
        builder.Property(x => x.Origen).HasMaxLength(50);

        builder.Property(x => x.LeadTimePactado).HasPrecision(12, 4);
        builder.Property(x => x.LeadTimeReal).HasPrecision(12, 4);
        builder.Property(x => x.ConsumoProm3).HasPrecision(14, 4);
        builder.Property(x => x.ConsumoProm12).HasPrecision(14, 4);
        builder.Property(x => x.ConsumoPromUsado).HasPrecision(14, 4);
        builder.Property(x => x.DesviacionConsumo).HasPrecision(14, 4);
        builder.Property(x => x.StockSeguridad).HasPrecision(14, 4);
        builder.Property(x => x.PuntoPedido).HasPrecision(14, 4);
        builder.Property(x => x.StockMinimo).HasPrecision(14, 4);
        builder.Property(x => x.StockMaximo).HasPrecision(14, 4);
        builder.Property(x => x.LoteCompra).HasPrecision(14, 4);
        builder.Property(x => x.MultiploCompra).HasPrecision(10, 2);
        builder.Property(x => x.PrecioPromedio).HasPrecision(14, 4);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);

        builder.HasOne(x => x.Planta)
            .WithMany()
            .HasForeignKey(x => x.PlantaCode)
            .HasPrincipalKey(x => x.Code)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Articulo)
            .WithMany()
            .HasForeignKey(x => x.ArticuloCode)
            .HasPrincipalKey(x => x.Code)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
