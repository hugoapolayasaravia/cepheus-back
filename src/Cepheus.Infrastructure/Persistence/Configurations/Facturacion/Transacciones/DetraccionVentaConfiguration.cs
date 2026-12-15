using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Transacciones
{
    public class DetraccionVentaConfiguration : IEntityTypeConfiguration<DetraccionVenta>
    {
        public void Configure(EntityTypeBuilder<DetraccionVenta> builder)
        {
            builder.ToTable("DetraccionesVenta", schema: "facturacion");

            builder.HasKey(x => new { x.Year, x.LotNumber });

            builder.Property(x => x.Year).IsRequired().HasColumnType("char(4)");
            builder.Property(x => x.LotNumber).IsRequired().HasColumnType("char(4)");

            builder.Property(x => x.StartDate).IsRequired().HasColumnType("date");
            builder.Property(x => x.EndDate).IsRequired().HasColumnType("date");
            builder.Property(x => x.ProcessDate).IsRequired().HasColumnType("date");
            builder.Property(x => x.PaymentDate).HasColumnType("date");

            builder.Property(x => x.Series1).HasColumnType("char(3)");
            builder.Property(x => x.Series2).HasColumnType("char(3)");

            builder.Property(x => x.Percentage).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.DocumentCount).IsRequired();
            builder.Property(x => x.TotalSol).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.Status).IsRequired();

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasMany(x => x.Documents).WithOne(d => d.Detraccion)
                .HasForeignKey(d => new { d.Year, d.LotNumber })
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.ProcessDate);
            builder.HasIndex(x => x.Status);
        }
    }
}
