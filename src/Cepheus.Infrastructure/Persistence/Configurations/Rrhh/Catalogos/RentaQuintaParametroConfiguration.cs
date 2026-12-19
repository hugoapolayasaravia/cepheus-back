using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class RentaQuintaParametroConfiguration : IEntityTypeConfiguration<RentaQuintaParametro>
    {
        public void Configure(EntityTypeBuilder<RentaQuintaParametro> builder)
        {
            builder.ToTable("RentaQuintaParametros", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.TipoPlanillaCode).IsRequired().HasColumnType("char(1)");
            builder.HasOne(x => x.TipoPlanilla).WithMany().HasForeignKey(x => x.TipoPlanillaCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.UitAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.PeriodsPerYear).IsRequired();
            builder.HasIndex(x => new { x.Year, x.TipoPlanillaCode }).IsUnique().HasDatabaseName("UX_RentaQuintaParametros_Year_TipoPlanillaCode");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
