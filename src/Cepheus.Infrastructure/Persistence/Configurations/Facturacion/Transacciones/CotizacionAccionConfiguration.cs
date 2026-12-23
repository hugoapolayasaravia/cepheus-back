using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Transacciones
{
    public class CotizacionAccionConfiguration : IEntityTypeConfiguration<CotizacionAccion>
    {
        public void Configure(EntityTypeBuilder<CotizacionAccion> builder)
        {
            builder.ToTable("CotizacionesAcciones", schema: "facturacion");

            builder.HasKey(x => new { x.NegocioCode, x.Year, x.Month, x.Code, x.Sequence });

            builder.Property(x => x.NegocioCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.Year).IsRequired().HasColumnType("char(4)");
            builder.Property(x => x.Month).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(8)");

            builder.Property(x => x.Sequence).ValueGeneratedOnAdd();

            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.ActionDate).IsRequired();
            builder.Property(x => x.UserLogin).IsRequired().HasMaxLength(50);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(EstadoAccionCotizacion.Generada)
                .HasSentinel(default(EstadoAccionCotizacion));

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.Cotizacion).WithMany(c => c.Acciones)
                .HasForeignKey(x => new { x.NegocioCode, x.Year, x.Month, x.Code })
                .HasPrincipalKey(c => new { c.NegocioCode, c.Year, c.Month, c.Code })
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
