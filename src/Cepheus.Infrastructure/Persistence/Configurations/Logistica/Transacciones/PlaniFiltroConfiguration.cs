using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniFiltroConfiguration : IEntityTypeConfiguration<PlaniFiltro>
{
    public void Configure(EntityTypeBuilder<PlaniFiltro> builder)
    {
        builder.ToTable("pln_filtro", schema: "logistica");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
        builder.Property(x => x.Metodo).HasMaxLength(50);
        builder.Property(x => x.Abc).HasMaxLength(10);
        builder.Property(x => x.Familia).HasMaxLength(200);
        builder.Property(x => x.SubFamilia).HasMaxLength(500);
        builder.Property(x => x.Proveedor).HasMaxLength(200);
        builder.Property(x => x.FamiliaExcluir).HasMaxLength(200);
        builder.Property(x => x.SubFamiliaExcluir).HasMaxLength(500);
        builder.Property(x => x.ArticuloDesde).HasColumnType("char(7)");
        builder.Property(x => x.ArticuloHasta).HasColumnType("char(7)");

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne(x => x.Planta)
            .WithMany()
            .HasForeignKey(x => x.PlantaCode)
            .HasPrincipalKey(x => x.Code)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PlantaCode, x.IsActive })
            .HasDatabaseName("IX_pln_filtro_Planta");
    }
}
