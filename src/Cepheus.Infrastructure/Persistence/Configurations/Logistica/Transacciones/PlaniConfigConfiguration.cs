using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniConfigConfiguration : IEntityTypeConfiguration<PlaniConfig>
{
    public void Configure(EntityTypeBuilder<PlaniConfig> builder)
    {
        builder.ToTable("pln_config", schema: "logistica");

        builder.HasKey(x => x.Code);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Descripcion).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Valor).IsRequired().HasMaxLength(100);
        builder.Property(x => x.TipoDato).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Grupo).HasMaxLength(50);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
