using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class VariablePlanillaConfiguration : IEntityTypeConfiguration<VariablePlanilla>
    {
        public void Configure(EntityTypeBuilder<VariablePlanilla> builder)
        {
            builder.ToTable("VariablesPlanilla", schema: "rrhh");

            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.Name).IsRequired().HasColumnType("varchar(100)");
            builder.Property(x => x.Kind).IsRequired().HasColumnType("char(1)");
            builder.Property(x => x.Value).HasColumnType("decimal(18,4)");
            builder.Property(x => x.ConceptType).HasColumnType("char(1)");
            builder.Property(x => x.Definition).HasColumnType("varchar(1000)");
            builder.Property(x => x.AvailableInPayroll).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.AvailableInCts).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.AvailableInGratification).IsRequired().HasDefaultValue(false);

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
