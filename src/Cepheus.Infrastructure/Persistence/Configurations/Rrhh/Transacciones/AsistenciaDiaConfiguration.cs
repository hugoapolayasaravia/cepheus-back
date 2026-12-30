using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Transacciones
{
    public class AsistenciaDiaConfiguration : IEntityTypeConfiguration<AsistenciaDia>
    {
        public void Configure(EntityTypeBuilder<AsistenciaDia> builder)
        {
            builder.ToTable("AsistenciaDias", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Year).IsRequired();
            builder.Property(x => x.WeekCode).IsRequired().HasColumnType("char(2)");
            builder.Property(x => x.TrabajadorCode).IsRequired().HasColumnType("char(5)");
            builder.Property(x => x.Date).IsRequired().HasColumnType("date");
            builder.Property(x => x.EntryMark).HasColumnType("time(0)");
            builder.Property(x => x.ExitMark).HasColumnType("time(0)");
            builder.Property(x => x.EarlyEntryAuthorized).HasColumnType("time(0)");
            builder.Property(x => x.AdjustedEntry).HasColumnType("time(0)");
            builder.Property(x => x.AdjustedExit).HasColumnType("time(0)");
            builder.Property(x => x.MotivoDiaCode).HasColumnType("char(2)");
            builder.HasOne(x => x.Trabajador).WithMany().HasForeignKey(x => x.TrabajadorCode).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.TrabajadorCode, x.Date }).IsUnique().HasDatabaseName("UX_AsistenciaDias_Trabajador_Fecha");
            builder.HasIndex(x => new { x.Year, x.WeekCode });

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
