using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class PlanillaNovedadConfiguration : IEntityTypeConfiguration<PlanillaNovedad>
    {
        public void Configure(EntityTypeBuilder<PlanillaNovedad> builder)
        {
            builder.ToTable("PlanillaNovedades", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.WeekCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Code).IsRequired().HasColumnType("varchar(5)");
            builder.Property(x => x.Amount).HasColumnType("decimal(18,4)");
            builder.HasIndex(x => new { x.Year, x.WeekCode, x.TrabajadorCode, x.Code }).IsUnique()
                .HasDatabaseName("UX_PlanillaNovedades_Semana_Trabajador_Codigo");

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
