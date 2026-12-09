using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniFormulaOpcionConfiguration : IEntityTypeConfiguration<PlaniFormulaOpcion>
{
    public void Configure(EntityTypeBuilder<PlaniFormulaOpcion> builder)
    {
        builder.ToTable("pln_formula_opcion", schema: "logistica");

        builder.HasKey(x => new { x.ConceptoCode, x.Code });
        builder.Property(x => x.ConceptoCode).IsRequired().HasMaxLength(3);
        builder.Property(x => x.Code).IsRequired().HasColumnType("char(1)");
        builder.Property(x => x.Descripcion).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Formula).IsRequired().HasMaxLength(300);
        builder.Property(x => x.DescripcionParametros).HasMaxLength(300);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasOne(x => x.Concepto)
            .WithMany(c => c.Opciones)
            .HasForeignKey(x => x.ConceptoCode)
            .HasPrincipalKey(c => c.Code)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
