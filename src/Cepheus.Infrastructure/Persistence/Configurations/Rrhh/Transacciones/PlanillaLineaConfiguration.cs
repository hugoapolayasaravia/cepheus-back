using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class PlanillaLineaConfiguration : IEntityTypeConfiguration<PlanillaLinea>
    {
        public void Configure(EntityTypeBuilder<PlanillaLinea> builder)
        {
            builder.ToTable("PlanillasTrabajadorLineas", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.ConceptoCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            builder.HasIndex(x => new { x.PlanillaTrabajadorId, x.ConceptoCode }).IsUnique()
                .HasDatabaseName("UX_PlanillasTrabajadorLineas_Planilla_Concepto");
        }
    }
}
