using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class TipoPlanillaConfiguration : IEntityTypeConfiguration<TipoPlanilla>
    {
        public void Configure(EntityTypeBuilder<TipoPlanilla> builder)
        {
            builder.ToTable("TiposPlanilla", schema: "rrhh");

            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(1)");
            builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Property(x => x.HoursPerPeriod).IsRequired().HasColumnType("decimal(6,2)").HasDefaultValue(0m);
            builder.Property(x => x.DaysPerPeriod).IsRequired().HasDefaultValue(0);

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
