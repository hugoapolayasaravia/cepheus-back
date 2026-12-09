using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniFormulaParametroConfiguration : IEntityTypeConfiguration<PlaniFormulaParametro>
{
    public void Configure(EntityTypeBuilder<PlaniFormulaParametro> builder)
    {
        builder.ToTable("pln_formula_parametro", schema: "logistica");

        builder.HasKey(x => new { x.ConceptoCode, x.OpcionCode, x.Code });
        builder.Property(x => x.ConceptoCode).IsRequired().HasMaxLength(3);
        builder.Property(x => x.OpcionCode).IsRequired().HasColumnType("char(1)");
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Descripcion).IsRequired().HasMaxLength(150);
        builder.Property(x => x.ValorDefault).HasMaxLength(100);
        builder.Property(x => x.TipoDato).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Origen).HasMaxLength(50);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);

        builder.HasOne(x => x.Opcion)
            .WithMany(o => o.Parametros)
            .HasForeignKey(x => new { x.ConceptoCode, x.OpcionCode })
            .HasPrincipalKey(o => new { o.ConceptoCode, o.Code })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
