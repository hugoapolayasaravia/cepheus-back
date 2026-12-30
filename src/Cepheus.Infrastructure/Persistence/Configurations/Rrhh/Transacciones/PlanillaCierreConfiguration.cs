using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class PlanillaCierreConfiguration : IEntityTypeConfiguration<PlanillaCierre>
    {
        public void Configure(EntityTypeBuilder<PlanillaCierre> builder)
        {
            builder.ToTable("PlanillaCierres", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.WeekCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.HasIndex(x => new { x.Year, x.WeekCode, x.TipoTrabajadorCode }).IsUnique()
                .HasDatabaseName("UX_PlanillaCierres_Semana_Tipo");

            builder.Property(x => x.AsientoContable).HasColumnType("char(13)");

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
