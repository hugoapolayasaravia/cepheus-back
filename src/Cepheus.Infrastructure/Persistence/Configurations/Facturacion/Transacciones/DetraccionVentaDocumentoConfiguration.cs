using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Transacciones
{
    public class DetraccionVentaDocumentoConfiguration : IEntityTypeConfiguration<DetraccionVentaDocumento>
    {
        public void Configure(EntityTypeBuilder<DetraccionVentaDocumento> builder)
        {
            builder.ToTable("DetraccionesVentaDocumentos", schema: "facturacion");

            builder.HasKey(x => new { x.Year, x.LotNumber, x.Line });

            builder.Property(x => x.Year).IsRequired().HasColumnType("char(4)");
            builder.Property(x => x.LotNumber).IsRequired().HasColumnType("char(4)");
            builder.Property(x => x.Line).IsRequired();

            builder.Property(x => x.PlantCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.ClienteCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Ruc).IsRequired().HasColumnType("varchar(15)");
            builder.Property(x => x.TypeCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.DocumentNumber).IsRequired().HasColumnType("char(10)");
            builder.Property(x => x.Amount).IsRequired().HasColumnType("decimal(18,2)");

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            // Amarrada a la factura de venta: no se puede borrar el comprobante mientras esté en un lote.
            builder.HasOne(x => x.Comprobante).WithMany()
                .HasForeignKey(x => new { x.TypeCode, x.DocumentNumber })
                .HasPrincipalKey(c => new { c.TypeCode, c.Number })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Cliente).WithMany()
                .HasForeignKey(x => x.ClienteCode)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Restrict);

            // Un comprobante solo puede estar en un lote (al anular un lote sus líneas se eliminan).
            builder.HasIndex(x => new { x.TypeCode, x.DocumentNumber }).IsUnique();
            builder.HasIndex(x => x.ClienteCode);
        }
    }
}
