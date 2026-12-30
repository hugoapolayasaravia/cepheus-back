using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Transacciones
{
    public class OrdenTrabajoVentaSaldoConfiguration : IEntityTypeConfiguration<OrdenTrabajoVentaSaldo>
    {
        public void Configure(EntityTypeBuilder<OrdenTrabajoVentaSaldo> builder)
        {
            builder.ToTable("OrdenesTrabajoVentaSaldos", schema: "facturacion");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.OriginCode).IsRequired().HasColumnType("char(8)");
            builder.Property(x => x.SaldoOrdenTrabajoCode).IsRequired().HasColumnType("char(8)");
            builder.Property(x => x.ProgramacionCode).HasColumnType("char(8)");
            builder.Property(x => x.ProductoTipoCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.ProductoCode).IsRequired().HasColumnType("char(4)");
            builder.Property(x => x.Quantity).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne<Cepheus.Domain.Facturacion.Transacciones.OrdenTrabajoVenta>().WithMany()
                .HasForeignKey(x => x.OriginCode).HasPrincipalKey(o => o.Code).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Cepheus.Domain.Facturacion.Transacciones.OrdenTrabajoVenta>().WithMany()
                .HasForeignKey(x => x.SaldoOrdenTrabajoCode).HasPrincipalKey(o => o.Code).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.OriginCode);
            builder.HasIndex(x => x.SaldoOrdenTrabajoCode);
        }
    }
}
