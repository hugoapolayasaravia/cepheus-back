using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class HorarioSemanaTrabajadorConfiguration : IEntityTypeConfiguration<HorarioSemanaTrabajador>
    {
        public void Configure(EntityTypeBuilder<HorarioSemanaTrabajador> builder)
        {
            builder.ToTable("HorariosSemanaTrabajador", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.WeekCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.HorarioCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.Trabajador).WithMany().HasForeignKey(x => x.TrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Horario).WithMany().HasForeignKey(x => x.HorarioCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.Year, x.WeekCode, x.TrabajadorCode }).IsUnique().HasDatabaseName("UX_HorariosSemanaTrabajador_Semana_Trabajador");
            builder.HasIndex(x => x.TrabajadorCode);

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
