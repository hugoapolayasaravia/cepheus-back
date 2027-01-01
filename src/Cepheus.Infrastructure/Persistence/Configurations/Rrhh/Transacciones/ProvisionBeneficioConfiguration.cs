using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class ProvisionBeneficioConfiguration : IEntityTypeConfiguration<ProvisionBeneficio>
    {
        public void Configure(EntityTypeBuilder<ProvisionBeneficio> builder)
        {
            builder.ToTable("ProvisionesBeneficios", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.Month).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.HasIndex(x => new { x.Year, x.Month, x.TipoTrabajadorCode }).IsUnique()
                .HasDatabaseName("UX_ProvisionesBeneficios_Mes_Tipo");
            builder.Property(x => x.AsientoContable).HasColumnType("char(13)");

            builder.HasMany(x => x.Detalles).WithOne(d => d.ProvisionBeneficio)
                .HasForeignKey(d => d.ProvisionBeneficioId).OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }

    public class ProvisionBeneficioDetalleConfiguration : IEntityTypeConfiguration<ProvisionBeneficioDetalle>
    {
        public void Configure(EntityTypeBuilder<ProvisionBeneficioDetalle> builder)
        {
            builder.ToTable("ProvisionesBeneficiosDetalle", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.HasIndex(x => new { x.ProvisionBeneficioId, x.TrabajadorCode }).IsUnique()
                .HasDatabaseName("UX_ProvisionesBeneficiosDetalle_Trabajador");

            builder.Property(x => x.SueldoBasico).HasColumnType("decimal(18,4)");
            builder.Property(x => x.OtrosIngresos).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Guardias).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Cts).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Vacaciones).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Gratificacion).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Total).HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.Trabajador).WithMany()
                .HasForeignKey(x => x.TrabajadorCode).HasPrincipalKey(t => t.Code)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
