using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Transacciones
{
    public class GuiaRemisionVentaTiemposConfiguration : IEntityTypeConfiguration<GuiaRemisionVentaTiempos>
    {
        public void Configure(EntityTypeBuilder<GuiaRemisionVentaTiempos> builder)
        {
            builder.ToTable("GuiasRemisionVentaTiempos", schema: "facturacion");
            builder.HasKey(x => x.GuiaNumber);
            builder.Property(x => x.GuiaNumber).IsRequired().HasColumnType("char(10)");
            builder.Property(x => x.Turn).IsRequired().HasColumnType("char(1)")
                .HasConversion(v => ((char)v).ToString(), s => (TurnoDespacho)s[0]);
            builder.Property(x => x.PlantDeparture).HasColumnType("time(0)");
            builder.Property(x => x.WorkArrival).HasColumnType("time(0)");
            builder.Property(x => x.PourStart).HasColumnType("time(0)");
            builder.Property(x => x.PourEnd).HasColumnType("time(0)");
            builder.Property(x => x.WorkDeparture).HasColumnType("time(0)");
            builder.Property(x => x.PlantArrival).HasColumnType("time(0)");
            builder.Property(x => x.Observations).HasMaxLength(100);
            builder.Property(x => x.ReferenceGuiaNumber).HasColumnType("char(10)");
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.Guia).WithOne()
                .HasForeignKey<GuiaRemisionVentaTiempos>(x => x.GuiaNumber)
                .HasPrincipalKey<GuiaRemisionVenta>(g => g.Number)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ProgramacionConcretoTiemposBombaConfiguration : IEntityTypeConfiguration<ProgramacionConcretoTiemposBomba>
    {
        public void Configure(EntityTypeBuilder<ProgramacionConcretoTiemposBomba> builder)
        {
            builder.ToTable("ProgramacionesConcretoTiemposBomba", schema: "facturacion");
            builder.HasKey(x => x.ProgramacionCode);
            builder.Property(x => x.ProgramacionCode).IsRequired().HasColumnType("char(8)");
            builder.Property(x => x.Turn).IsRequired().HasColumnType("char(1)")
                .HasConversion(v => ((char)v).ToString(), s => (TurnoDespacho)s[0]);
            builder.Property(x => x.PlantDeparture).HasColumnType("time(0)");
            builder.Property(x => x.WorkArrival).HasColumnType("time(0)");
            builder.Property(x => x.SetupStart).HasColumnType("time(0)");
            builder.Property(x => x.SetupEnd).HasColumnType("time(0)");
            builder.Property(x => x.PumpingStart).HasColumnType("time(0)");
            builder.Property(x => x.PumpingEnd).HasColumnType("time(0)");
            builder.Property(x => x.TeardownStart).HasColumnType("time(0)");
            builder.Property(x => x.TeardownEnd).HasColumnType("time(0)");
            builder.Property(x => x.WorkDeparture).HasColumnType("time(0)");
            builder.Property(x => x.PlantArrival).HasColumnType("time(0)");
            builder.Property(x => x.Observations).HasMaxLength(200);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.Programacion).WithOne()
                .HasForeignKey<ProgramacionConcretoTiemposBomba>(x => x.ProgramacionCode)
                .HasPrincipalKey<ProgramacionConcreto>(p => p.Code)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
