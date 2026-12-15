using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Contabilidad.Transacciones
{
    public class DocumentoCompraGuiaTransporteConfiguration : IEntityTypeConfiguration<DocumentoCompraGuiaTransporte>
    {
        public void Configure(EntityTypeBuilder<DocumentoCompraGuiaTransporte> builder)
        {
            builder.ToTable("DocumentoCompraGuiasTransporte", schema: "contabilidad");

            builder.HasKey(x => new { x.ComprobantePagoCode, x.NumeroDocumento, x.ProveedorCode, x.GuiaNumber });

            builder.Property(x => x.ComprobantePagoCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.NumeroDocumento).IsRequired().HasColumnType("char(15)");
            builder.Property(x => x.ProveedorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.GuiaNumber).IsRequired().HasColumnType("char(10)");
            builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TransportistaCode).IsRequired().HasColumnType("char(4)");

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.DocumentoCompra)
                .WithMany()
                .HasForeignKey(x => new { x.ComprobantePagoCode, x.NumeroDocumento, x.ProveedorCode })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Guia)
                .WithMany()
                .HasForeignKey(x => x.GuiaNumber)
                .HasPrincipalKey(g => g.Number)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Planta)
                .WithMany()
                .HasForeignKey(x => x.PlantaCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Transportista)
                .WithMany()
                .HasForeignKey(x => x.TransportistaCode)
                .HasPrincipalKey(t => t.Code)
                .OnDelete(DeleteBehavior.Restrict);

            // Una guía solo se asigna a un documento.
            builder.HasIndex(x => x.GuiaNumber).IsUnique();
        }
    }
}
