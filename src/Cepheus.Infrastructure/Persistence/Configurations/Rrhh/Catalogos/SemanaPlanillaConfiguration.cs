using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class SemanaPlanillaConfiguration : IEntityTypeConfiguration<SemanaPlanilla>
    {
        public void Configure(EntityTypeBuilder<SemanaPlanilla> builder)
        {
            builder.ToTable("SemanasPlanilla", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.StartDate).IsRequired().HasColumnType("date");
            builder.Property(x => x.EndDate).IsRequired().HasColumnType("date");
            builder.HasIndex(x => new { x.Year, x.Code }).IsUnique().HasDatabaseName("UX_SemanasPlanilla_Year_Code");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
