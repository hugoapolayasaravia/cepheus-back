using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class HorarioConfiguration : IEntityTypeConfiguration<Horario>
    {
        public void Configure(EntityTypeBuilder<Horario> builder)
        {
            builder.ToTable("Horarios", schema: "rrhh");

            builder.HasKey(x => x.Code);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasColumnType("char(3)");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.ScheduleType).IsRequired().HasColumnType("char(3)").HasDefaultValue("001");
            builder.Property(x => x.HasMeals).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.TopeHorasOrdinariasCode).HasColumnType("char(2)");
            builder.HasOne(x => x.TopeHorasOrdinarias).WithMany().HasForeignKey(x => x.TopeHorasOrdinariasCode).OnDelete(DeleteBehavior.Restrict);

            // El script solo define UNIQUE(codigo); no hay UNIQUE(nombre) en rrhh.horario.

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.CreatedBy)
                .HasMaxLength(250);

            builder.Property(x => x.UpdatedBy)
                .HasMaxLength(250);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}