using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class ControlFijoValorConfiguration : IEntityTypeConfiguration<ControlFijoValor>
    {
        public void Configure(EntityTypeBuilder<ControlFijoValor> builder)
        {
            builder.ToTable("ControlesFijosValores", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.ControlFijoCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.ControlFijo).WithMany().HasForeignKey(x => x.ControlFijoCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Value).IsRequired().HasColumnType("decimal(18,4)");
            builder.Property(x => x.ValidFrom).IsRequired().HasColumnType("date");
            builder.Property(x => x.ValidTo).HasColumnType("date");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
