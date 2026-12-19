using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class ConceptoTipoTrabajadorConfiguration : IEntityTypeConfiguration<ConceptoTipoTrabajador>
    {
        public void Configure(EntityTypeBuilder<ConceptoTipoTrabajador> builder)
        {
            builder.ToTable("ConceptosTiposTrabajador", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.TipoTrabajador).WithMany().HasForeignKey(x => x.TipoTrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.ConceptoCode).IsRequired().HasColumnType("char(5)");
            builder.HasOne(x => x.Concepto).WithMany().HasForeignKey(x => x.ConceptoCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.AccountCode).HasColumnType("varchar(20)");
            builder.Property(x => x.AnnexCode).HasColumnType("varchar(10)");
            builder.Property(x => x.IsFixedIncome).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.SortOrder).IsRequired();
            builder.Property(x => x.SecondarySortOrder).IsRequired();
            builder.HasIndex(x => new { x.TipoTrabajadorCode, x.ConceptoCode }).IsUnique().HasDatabaseName("UX_ConceptosTiposTrabajador_TipoTrabajadorCode_ConceptoCode");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
