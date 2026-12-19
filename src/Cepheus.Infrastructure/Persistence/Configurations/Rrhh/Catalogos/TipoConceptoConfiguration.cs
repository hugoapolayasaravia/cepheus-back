using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class TipoConceptoConfiguration : IEntityTypeConfiguration<TipoConcepto>
    {
        public void Configure(EntityTypeBuilder<TipoConcepto> builder)
        {
            builder.ToTable("TiposConcepto", schema: "rrhh");

            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(4)");
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
