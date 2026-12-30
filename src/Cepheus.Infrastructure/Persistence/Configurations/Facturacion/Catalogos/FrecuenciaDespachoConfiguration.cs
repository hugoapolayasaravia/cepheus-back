using Cepheus.Domain.Facturacion.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Catalogos
{
    public class FrecuenciaDespachoConfiguration : IEntityTypeConfiguration<FrecuenciaDespacho>
    {
        public void Configure(EntityTypeBuilder<FrecuenciaDespacho> builder)
        {
            builder.ToTable("FrecuenciasDespacho", schema: "facturacion");
            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.Minutes).IsRequired();
            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
