using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class HorarioSubAreaConfiguration : IEntityTypeConfiguration<HorarioSubArea>
    {
        public void Configure(EntityTypeBuilder<HorarioSubArea> builder)
        {
            builder.ToTable("HorariosSubAreas", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.SubAreaCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.SubArea).WithMany().HasForeignKey(x => x.SubAreaCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.HorarioCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.Horario).WithMany().HasForeignKey(x => x.HorarioCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.SubAreaCode, x.HorarioCode }).IsUnique().HasDatabaseName("UX_HorariosSubAreas_SubAreaCode_HorarioCode");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
