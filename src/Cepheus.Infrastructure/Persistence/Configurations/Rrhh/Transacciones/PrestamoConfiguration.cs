using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class PrestamoConfiguration : IEntityTypeConfiguration<Prestamo>
    {
        public void Configure(EntityTypeBuilder<Prestamo> builder)
        {
            builder.ToTable("Prestamos", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Origen).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.Tipo).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.Fecha).HasColumnType("date");
            builder.Property(x => x.Monto).HasColumnType("decimal(18,2)");
            builder.HasOne(x => x.Trabajador).WithMany().HasForeignKey(x => x.TrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.Cuotas).WithOne(x => x.Prestamo).HasForeignKey(x => x.PrestamoId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.TrabajadorCode, x.Numero }).IsUnique()
                .HasDatabaseName("UX_Prestamos_Trabajador_Numero");

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }

    public class PrestamoCuotaConfiguration : IEntityTypeConfiguration<PrestamoCuota>
    {
        public void Configure(EntityTypeBuilder<PrestamoCuota> builder)
        {
            builder.ToTable("PrestamosCuotas", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.WeekCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.Monto).HasColumnType("decimal(18,2)");
            builder.HasIndex(x => new { x.PrestamoId, x.Numero });
            builder.HasIndex(x => new { x.Year, x.WeekCode });

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
        }
    }
}
