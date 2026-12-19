using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class RentaQuintaTramoConfiguration : IEntityTypeConfiguration<RentaQuintaTramo>
    {
        public void Configure(EntityTypeBuilder<RentaQuintaTramo> builder)
        {
            builder.ToTable("RentaQuintaTramos", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.Sequence).IsRequired();
            builder.Property(x => x.FromUit).IsRequired().HasColumnType("decimal(9,2)");
            builder.Property(x => x.ToUit).HasColumnType("decimal(9,2)");
            builder.Property(x => x.Rate).IsRequired().HasColumnType("decimal(5,2)");
            builder.HasIndex(x => new { x.Year, x.Sequence }).IsUnique().HasDatabaseName("UX_RentaQuintaTramos_Year_Sequence");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
