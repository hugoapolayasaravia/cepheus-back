using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class TipoTrabajadorConfiguration : IEntityTypeConfiguration<TipoTrabajador>
    {
        public void Configure(EntityTypeBuilder<TipoTrabajador> builder)
        {
            builder.ToTable("TiposTrabajador", schema: "rrhh");

            builder.HasKey(x => x.Code);

            builder.Property(x => x.TipoPlanillaCode).HasColumnType("char(1)");

            builder.Property(x => x.Code)
                .IsRequired()
                .HasColumnType("char(3)");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            // El script solo define UNIQUE(codigo); no hay UNIQUE(nombre) en rrhh.tipo_trabajador.

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.CreatedBy)
                .HasMaxLength(250);

            builder.Property(x => x.UpdatedBy)
                .HasMaxLength(250);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}