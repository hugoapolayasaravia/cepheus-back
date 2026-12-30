using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class PlanillaTrabajadorConfiguration : IEntityTypeConfiguration<PlanillaTrabajador>
    {
        public void Configure(EntityTypeBuilder<PlanillaTrabajador> builder)
        {
            builder.ToTable("PlanillasTrabajador", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.WeekCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.AfpCode).HasColumnType("char(3)");
            builder.Property(x => x.SueldoBasico).HasColumnType("decimal(18,4)");
            builder.Property(x => x.HorasOrdinarias).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Horas25).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Horas35).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Horas40).HasColumnType("decimal(18,2)");
            builder.Property(x => x.HorasDescanso).HasColumnType("decimal(18,2)");
            builder.Property(x => x.TotalIngresos).HasColumnType("decimal(18,2)");
            builder.Property(x => x.TotalDescuentos).HasColumnType("decimal(18,2)");
            builder.Property(x => x.TotalAportes).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Neto).HasColumnType("decimal(18,2)");
            builder.Property(x => x.AfectoQuinta).HasColumnType("decimal(18,2)");
            builder.HasOne(x => x.Trabajador).WithMany().HasForeignKey(x => x.TrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.Lineas).WithOne().HasForeignKey(x => x.PlanillaTrabajadorId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.Year, x.WeekCode, x.TrabajadorCode }).IsUnique()
                .HasDatabaseName("UX_PlanillasTrabajador_Semana_Trabajador");
            builder.HasIndex(x => x.TrabajadorCode);

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
