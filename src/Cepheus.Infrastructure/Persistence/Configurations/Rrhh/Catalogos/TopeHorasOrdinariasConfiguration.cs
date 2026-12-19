using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class TopeHorasOrdinariasConfiguration : IEntityTypeConfiguration<TopeHorasOrdinarias>
    {
        public void Configure(EntityTypeBuilder<TopeHorasOrdinarias> builder)
        {
            builder.ToTable("TopesHorasOrdinarias", schema: "rrhh");

            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Hours).IsRequired().HasColumnType("decimal(6,2)").HasDefaultValue(0m);

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
