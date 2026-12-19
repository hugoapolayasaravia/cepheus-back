using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class HorarioDiaConfiguration : IEntityTypeConfiguration<HorarioDia>
    {
        public void Configure(EntityTypeBuilder<HorarioDia> builder)
        {
            builder.ToTable("HorariosDias", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.HorarioCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.Horario).WithMany().HasForeignKey(x => x.HorarioCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.WeekDay).IsRequired();
            builder.Property(x => x.IsRestDay).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.EntryTime).HasColumnType("varchar(5)");
            builder.Property(x => x.ExitTime).HasColumnType("varchar(5)");
            builder.Property(x => x.LunchStart).HasColumnType("varchar(5)");
            builder.Property(x => x.LunchEnd).HasColumnType("varchar(5)");
            builder.Property(x => x.DinnerStart).HasColumnType("varchar(5)");
            builder.Property(x => x.DinnerEnd).HasColumnType("varchar(5)");
            builder.Property(x => x.ToleranceMinutes).IsRequired();
            builder.HasIndex(x => new { x.HorarioCode, x.WeekDay }).IsUnique().HasDatabaseName("UX_HorariosDias_HorarioCode_WeekDay");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
