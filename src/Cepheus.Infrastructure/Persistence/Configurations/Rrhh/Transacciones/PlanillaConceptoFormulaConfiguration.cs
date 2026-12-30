using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class PlanillaConceptoFormulaConfiguration : IEntityTypeConfiguration<PlanillaConceptoFormula>
    {
        public void Configure(EntityTypeBuilder<PlanillaConceptoFormula> builder)
        {
            builder.ToTable("PlanillaConceptosFormulas", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.TrabajadorCode).HasColumnType("char(5)");
            builder.Property(x => x.ConceptoCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.FormulaCode).HasColumnType("char(3)");
            builder.HasIndex(x => new { x.TipoTrabajadorCode, x.TrabajadorCode, x.ConceptoCode }).IsUnique()
                .HasFilter(null).HasDatabaseName("UX_PlanillaConceptosFormulas_Tipo_Trabajador_Concepto");

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
