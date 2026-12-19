using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class ConceptoAfectacionConfiguration : IEntityTypeConfiguration<ConceptoAfectacion>
    {
        public void Configure(EntityTypeBuilder<ConceptoAfectacion> builder)
        {
            builder.ToTable("ConceptosAfectaciones", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.ConceptoCode).IsRequired().HasColumnType("char(5)");
            builder.HasOne(x => x.Concepto).WithMany().HasForeignKey(x => x.ConceptoCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Side).IsRequired().HasColumnType("char(1)");
            builder.Property(x => x.AfectoConceptoCode).IsRequired().HasColumnType("char(5)");
            builder.HasOne(x => x.AfectoConcepto).WithMany().HasForeignKey(x => x.AfectoConceptoCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.ConceptoCode, x.Side, x.AfectoConceptoCode }).IsUnique().HasDatabaseName("UX_ConceptosAfectaciones_ConceptoCode_Side_AfectoConceptoCode");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
