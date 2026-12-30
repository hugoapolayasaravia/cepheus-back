using Cepheus.Domain.Facturacion.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Catalogos
{
    public class CoordinadorDespachoConfiguration : IEntityTypeConfiguration<CoordinadorDespacho>
    {
        public void Configure(EntityTypeBuilder<CoordinadorDespacho> builder)
        {
            builder.ToTable("CoordinadoresDespacho", schema: "facturacion");
            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Name).IsRequired().HasMaxLength(60);
            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
