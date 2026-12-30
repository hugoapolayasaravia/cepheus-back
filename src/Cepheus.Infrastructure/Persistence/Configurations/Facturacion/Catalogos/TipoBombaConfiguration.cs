using Cepheus.Domain.Facturacion.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Facturacion.Catalogos
{
    public class TipoBombaConfiguration : IEntityTypeConfiguration<TipoBomba>
    {
        public void Configure(EntityTypeBuilder<TipoBomba> builder)
        {
            builder.ToTable("TiposBomba", schema: "facturacion");
            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }

    public class BombaConcretoConfiguration : IEntityTypeConfiguration<BombaConcreto>
    {
        public void Configure(EntityTypeBuilder<BombaConcreto> builder)
        {
            builder.ToTable("BombasConcreto", schema: "facturacion");
            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("varchar(6)");
            builder.Property(x => x.TipoBombaCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.TipoBomba).WithMany(t => t.Bombas)
                .HasForeignKey(x => x.TipoBombaCode)
                .HasPrincipalKey(t => t.Code)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
