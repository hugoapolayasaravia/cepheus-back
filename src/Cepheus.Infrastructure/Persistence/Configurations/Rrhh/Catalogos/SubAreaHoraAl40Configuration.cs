using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class SubAreaHoraAl40Configuration : IEntityTypeConfiguration<SubAreaHoraAl40>
    {
        public void Configure(EntityTypeBuilder<SubAreaHoraAl40> builder)
        {
            builder.ToTable("SubAreasHorasAl40", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.SubAreaCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.SubArea).WithMany().HasForeignKey(x => x.SubAreaCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.StartTime).IsRequired().HasColumnType("varchar(5)");
            builder.Property(x => x.EndTime).HasColumnType("varchar(5)");
            builder.HasIndex(x => new { x.SubAreaCode }).IsUnique().HasDatabaseName("UX_SubAreasHorasAl40_SubAreaCode");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
