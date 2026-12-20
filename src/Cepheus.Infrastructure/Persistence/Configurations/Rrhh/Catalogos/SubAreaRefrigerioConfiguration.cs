using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class SubAreaRefrigerioConfiguration : IEntityTypeConfiguration<SubAreaRefrigerio>
    {
        public void Configure(EntityTypeBuilder<SubAreaRefrigerio> builder)
        {
            builder.ToTable("SubAreasRefrigerios", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.SubAreaCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.SubArea).WithMany().HasForeignKey(x => x.SubAreaCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.TipoTrabajadorCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.TipoTrabajador).WithMany().HasForeignKey(x => x.TipoTrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.HasLunch).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.LunchMinutes).IsRequired();
            builder.Property(x => x.HasDinner).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.DinnerMinutes).IsRequired();
            builder.HasIndex(x => new { x.SubAreaCode, x.TipoTrabajadorCode }).IsUnique().HasDatabaseName("UX_SubAreasRefrigerios_SubAreaCode_TipoTrabajadorCode");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
