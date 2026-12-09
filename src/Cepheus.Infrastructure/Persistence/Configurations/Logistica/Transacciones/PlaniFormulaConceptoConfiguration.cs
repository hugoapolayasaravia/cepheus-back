using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Logistica.Transacciones;

public class PlaniFormulaConceptoConfiguration : IEntityTypeConfiguration<PlaniFormulaConcepto>
{
    public void Configure(EntityTypeBuilder<PlaniFormulaConcepto> builder)
    {
        builder.ToTable("pln_formula_concepto", schema: "logistica");

        builder.HasKey(x => x.Code);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(3);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.FormulaDefault).HasMaxLength(300);

        builder.Property(x => x.CreatedBy).HasMaxLength(250);
        builder.Property(x => x.UpdatedBy).HasMaxLength(250);
    }
}
