using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Rrhh.Catalogos
{
    public class AfpTasaConfiguration : IEntityTypeConfiguration<AfpTasa>
    {
        public void Configure(EntityTypeBuilder<AfpTasa> builder)
        {
            builder.ToTable("AfpTasas", schema: "rrhh");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.AfpCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.Afp).WithMany().HasForeignKey(x => x.AfpCode).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.ValidFrom).IsRequired().HasColumnType("date");
            builder.Property(x => x.ValidTo).HasColumnType("date");
            builder.Property(x => x.MandatoryContribution).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.DisabilityInsurance).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.VariableCommission).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.FixedCommission).HasColumnType("decimal(18,2)");
            builder.Property(x => x.BalanceCommission).HasColumnType("decimal(5,2)");

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
