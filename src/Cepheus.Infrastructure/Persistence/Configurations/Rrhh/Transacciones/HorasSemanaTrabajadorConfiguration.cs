using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class HorasSemanaTrabajadorConfiguration : IEntityTypeConfiguration<HorasSemanaTrabajador>
    {
        public void Configure(EntityTypeBuilder<HorasSemanaTrabajador> builder)
        {
            builder.ToTable("HorasSemanaTrabajador", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.WeekCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.OrdinaryHours).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Overtime25Hours).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Overtime35Hours).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Overtime40Hours).HasColumnType("decimal(18,2)");
            builder.Property(x => x.RestHolidayHours).HasColumnType("decimal(18,2)");
            builder.Property(x => x.CompensatedHours).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Dominical).HasColumnType("decimal(18,2)");
            builder.HasOne(x => x.Trabajador).WithMany().HasForeignKey(x => x.TrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.Year, x.WeekCode, x.TrabajadorCode }).IsUnique().HasDatabaseName("UX_HorasSemanaTrabajador_Semana_Trabajador");
            builder.HasIndex(x => x.TrabajadorCode);

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
