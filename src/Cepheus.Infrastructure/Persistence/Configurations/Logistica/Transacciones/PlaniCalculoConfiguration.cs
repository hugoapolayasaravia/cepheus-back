using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniCalculoConfiguration : IEntityTypeConfiguration<PlaniCalculo>
{
    public void Configure(EntityTypeBuilder<PlaniCalculo> builder)
    {
        builder.ToTable("pln_calculo", schema: "logistica");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ArticuloCode).IsRequired().HasColumnType("char(7)");
        builder.Property(x => x.Metodo).HasConversion<string>().HasMaxLength(3);
        builder.Property(x => x.Abc).HasConversion<string>().HasMaxLength(1);
        builder.Property(x => x.ConsumoPromedioUsado).HasPrecision(14, 4);
        builder.Property(x => x.ConsumoDiario).HasPrecision(14, 4);
        builder.Property(x => x.LeadTimeUsado).HasPrecision(12, 4);
        builder.Property(x => x.StockSeguridad).HasPrecision(14, 4);
        builder.Property(x => x.PuntoPedido).HasPrecision(14, 4);
        builder.Property(x => x.StockMinimo).HasPrecision(14, 4);
        builder.Property(x => x.StockMaximo).HasPrecision(14, 4);
        builder.Property(x => x.StockActual).HasPrecision(14, 4);
        builder.Property(x => x.StockTransito).HasPrecision(14, 4);
        builder.Property(x => x.StockPrevisto).HasPrecision(14, 4);
        builder.Property(x => x.CantidadSugerida).HasPrecision(14, 4);
        builder.Property(x => x.PrecioPromedio).HasPrecision(14, 4);
        builder.Property(x => x.ValorSugerido).HasPrecision(18, 4);
        builder.Property(x => x.Motivo).HasMaxLength(200);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);

        builder.HasOne(x => x.Articulo)
            .WithMany()
            .HasForeignKey(x => x.ArticuloCode)
            .HasPrincipalKey(x => x.Code)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Corrida)
            .WithMany(c => c.Calculos)
            .HasForeignKey(x => x.CorridaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.CorridaId, x.ArticuloCode })
            .IsUnique()
            .HasDatabaseName("UX_pln_calculo_Corrida_Articulo");
    }
}
