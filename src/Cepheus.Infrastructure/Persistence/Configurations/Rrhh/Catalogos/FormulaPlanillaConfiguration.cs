using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class FormulaPlanillaConfiguration : IEntityTypeConfiguration<FormulaPlanilla>
    {
        public void Configure(EntityTypeBuilder<FormulaPlanilla> builder)
        {
            builder.ToTable("FormulasPlanilla", schema: "rrhh");

            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.FormulaType).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.TipoTrabajador).WithMany().HasForeignKey(x => x.TipoTrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Name).IsRequired().HasColumnType("varchar(100)");
            builder.Property(x => x.Expression).IsRequired().HasColumnType("varchar(4000)");
            builder.Property(x => x.PeriodsValue).IsRequired();
            builder.Property(x => x.AccountCode).HasColumnType("varchar(20)");
            builder.Property(x => x.AnnexCode).HasColumnType("varchar(10)");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
