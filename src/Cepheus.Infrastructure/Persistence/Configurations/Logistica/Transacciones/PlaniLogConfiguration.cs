using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniLogConfiguration : IEntityTypeConfiguration<PlaniLog>
{
    public void Configure(EntityTypeBuilder<PlaniLog> builder)
    {
        builder.ToTable("pln_log", schema: "logistica");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.PlantaCode).HasColumnType("char(2)");
        builder.Property(x => x.ArticuloCode).HasColumnType("char(7)");
        builder.Property(x => x.Origen).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Tipo).IsRequired().HasMaxLength(10);
        builder.Property(x => x.Mensaje).IsRequired().HasMaxLength(500);

        builder.HasIndex(x => new { x.PlantaCode, x.Fecha })
            .HasDatabaseName("IX_pln_log_Planta_Fecha");
    }
}
