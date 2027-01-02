using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class GratificacionConfiguration : IEntityTypeConfiguration<Gratificacion>
    {
        public void Configure(EntityTypeBuilder<Gratificacion> builder)
        {
            builder.ToTable("Gratificaciones", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.Month).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.LaborDesde).HasColumnType("date");
            builder.Property(x => x.LaborHasta).HasColumnType("date");
            builder.HasIndex(x => new { x.Year, x.Month, x.TipoTrabajadorCode }).IsUnique()
                .HasDatabaseName("UX_Gratificaciones_Mes_Tipo");

            builder.HasMany(x => x.Detalles).WithOne(d => d.Gratificacion)
                .HasForeignKey(d => d.GratificacionId).OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }

    public class GratificacionDetalleConfiguration : IEntityTypeConfiguration<GratificacionDetalle>
    {
        public void Configure(EntityTypeBuilder<GratificacionDetalle> builder)
        {
            builder.ToTable("GratificacionesDetalle", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.HasIndex(x => new { x.GratificacionId, x.TrabajadorCode }).IsUnique()
                .HasDatabaseName("UX_GratificacionesDetalle_Trabajador");

            builder.Property(x => x.SueldoBasico).HasColumnType("decimal(18,4)");
            builder.Property(x => x.AsignacionFamiliar).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Promedios).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Base).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Importe).HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.Trabajador).WithMany()
                .HasForeignKey(x => x.TrabajadorCode).HasPrincipalKey(t => t.Code)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
