using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Transacciones
{
    public class ProgramacionBombaConfiguration : IEntityTypeConfiguration<ProgramacionBomba>
    {
        public void Configure(EntityTypeBuilder<ProgramacionBomba> builder)
        {
            builder.ToTable("ProgramacionesBomba", schema: "facturacion");
            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(8)");
            builder.Property(x => x.ProgramDate).IsRequired().HasColumnType("date");
            builder.Property(x => x.ProgramTime).IsRequired().HasColumnType("time(0)");
            builder.Property(x => x.Turn).IsRequired().HasColumnType("char(1)")
                .HasConversion(v => ((char)v).ToString(), s => (TurnoDespacho)s[0]);
            builder.Property(x => x.PumpCode).IsRequired().HasColumnType("varchar(6)");
            builder.Property(x => x.ClienteCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.ObraCode).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.Address).IsRequired().HasMaxLength(150);
            builder.Property(x => x.UbigeoCode).HasColumnType("char(6)");
            builder.Property(x => x.Volume).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.ElementoCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.FrequencyCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.Tubes).IsRequired();
            builder.Property(x => x.Supports).IsRequired();
            builder.Property(x => x.CoordinatorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Observations).HasMaxLength(650);
            builder.Property(x => x.EstimatedDuration).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.EstimatedEnd).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Status).IsRequired().HasConversion<int>();
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.Pump).WithMany().HasForeignKey(x => x.PumpCode)
                .HasPrincipalKey(b => b.Code).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteCode)
                .HasPrincipalKey(c => c.Code).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Elemento).WithMany().HasForeignKey(x => x.ElementoCode)
                .HasPrincipalKey(e => e.Code).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Frequency).WithMany().HasForeignKey(x => x.FrequencyCode)
                .HasPrincipalKey(f => f.Code).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Coordinator).WithMany().HasForeignKey(x => x.CoordinatorCode)
                .HasPrincipalKey(t => t.Code).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Obra).WithMany()
                .HasForeignKey(x => new { x.ClienteCode, x.ObraCode })
                .HasPrincipalKey(o => new { o.ClienteCode, o.Code })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ProgramDate);
            builder.HasIndex(x => x.Status);
        }
    }
}
