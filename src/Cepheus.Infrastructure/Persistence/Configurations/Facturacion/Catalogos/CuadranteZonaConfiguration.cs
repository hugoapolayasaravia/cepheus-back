using Cepheus.Domain.Facturacion.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Catalogos
{
    public class CuadranteZonaConfiguration : IEntityTypeConfiguration<CuadranteZona>
    {
        public void Configure(EntityTypeBuilder<CuadranteZona> builder)
        {
            builder.ToTable("CuadrantesZona", schema: "facturacion");
            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("varchar(4)");
            builder.Property(x => x.District).IsRequired().HasMaxLength(60);
            builder.Property(x => x.UbigeoCode).HasColumnType("char(6)");
            builder.Property(x => x.Reference).IsRequired().HasMaxLength(100);
            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasMany(x => x.Plantas).WithOne(p => p.Cuadrante)
                .HasForeignKey(p => p.CuadranteCode)
                .HasPrincipalKey(c => c.Code)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class CuadranteZonaPlantaConfiguration : IEntityTypeConfiguration<CuadranteZonaPlanta>
    {
        public void Configure(EntityTypeBuilder<CuadranteZonaPlanta> builder)
        {
            builder.ToTable("CuadrantesZonaPlanta", schema: "facturacion");
            builder.HasKey(x => new { x.CuadranteCode, x.PlantCode });
            builder.Property(x => x.CuadranteCode).IsRequired().HasColumnType("varchar(4)");
            builder.Property(x => x.PlantCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.DistanceKm).IsRequired().HasColumnType("decimal(9,3)");

            builder.HasOne(x => x.Planta).WithMany()
                .HasForeignKey(x => x.PlantCode)
                .HasPrincipalKey(p => p.Code)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
