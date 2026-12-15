using Cepheus.Domain.Facturacion.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Catalogos
{
    public class FleteTarifaConfiguration : IEntityTypeConfiguration<FleteTarifa>
    {
        public void Configure(EntityTypeBuilder<FleteTarifa> builder)
        {
            builder.ToTable("FletesTarifa", schema: "facturacion");

            builder.HasKey(x => new
            {
                x.FleteCode,
                x.PlantaCode,
                x.ProductoTipoCode,
                x.ProductoCode,
                x.TransportistaCode
            });

            builder.Property(x => x.FleteCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.ProductoTipoCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.ProductoCode).IsRequired().HasColumnType("char(4)");
            builder.Property(x => x.TransportistaCode).IsRequired().HasColumnType("char(4)").HasDefaultValue("0000");

            builder.Property(x => x.Amount).IsRequired().HasColumnType("decimal(18,5)").HasDefaultValue(0m);

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);

            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.Flete)
                .WithMany()
                .HasForeignKey(x => x.FleteCode)
                .HasPrincipalKey(f => f.Code)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Planta)
                .WithMany()
                .HasForeignKey(x => x.PlantaCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Producto)
                .WithMany()
                .HasForeignKey(x => new { x.ProductoTipoCode, x.ProductoCode })
                .HasPrincipalKey(p => new { p.TipoProductoCode, p.Code })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ProductoTipoCode, x.ProductoCode });
            builder.HasIndex(x => x.PlantaCode);
        }
    }
}
