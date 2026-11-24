// Cepheus.Infrastructure/Persistence/Configurations/Logistica/Transacciones/OrdenServicioPedidoOrigenConfiguration.cs
using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones
{
    public class OrdenServicioPedidoOrigenConfiguration : IEntityTypeConfiguration<OrdenServicioPedidoOrigen>
    {
        public void Configure(EntityTypeBuilder<OrdenServicioPedidoOrigen> builder)
        {
            builder.ToTable("OrdenServicioPedidoOrigenes", schema: "logistica");

            builder.HasKey(x => new { x.PlantaCode, x.OrdenServicioCode, x.OrdenServicioItemNumber, x.PedidoCode, x.PedidoItemNumber });

            builder.Property(x => x.PlantaCode).HasColumnType("char(2)").IsRequired();
            builder.Property(x => x.OrdenServicioCode).HasColumnType("char(6)").IsRequired();

            builder.HasOne(x => x.OrdenServicioDetalle)
                .WithMany(x => x.Origenes)
                .HasForeignKey(x => new { x.PlantaCode, x.OrdenServicioCode, x.OrdenServicioItemNumber })
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.PedidoCode).IsRequired().HasColumnType("char(6)");
            builder.HasOne(x => x.PedidoDetalle)
                .WithMany(x => x.OrigenesServicio)
                .HasForeignKey(x => new { x.PlantaCode, x.PedidoCode, x.PedidoItemNumber })
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.CantidadTomada).IsRequired().HasColumnType("decimal(18,2)");

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
