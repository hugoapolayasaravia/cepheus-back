using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cepheus.Infrastructure.Persistence.Configurations.Contabilidad.Transacciones
{
    public class ChequeVarioConfiguration : IEntityTypeConfiguration<ChequeVario>
    {
        public void Configure(EntityTypeBuilder<ChequeVario> builder)
        {
            builder.ToTable("ChequesVarios", schema: "contabilidad");

            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasColumnType("char(10)");

            builder.Property(x => x.NumeroCheque).IsRequired().HasMaxLength(10);
            builder.Property(x => x.NumeroControl).IsRequired().HasColumnType("char(1)").HasDefaultValue("*");

            builder.Property(x => x.BancoCode).IsRequired().HasColumnType("char(3)");
            builder.HasOne(x => x.Banco).WithMany().HasForeignKey(x => x.BancoCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.CuentaBancariaNumero).IsRequired().HasColumnType("char(20)");
            builder.HasOne(x => x.CuentaBancaria).WithMany()
                .HasForeignKey(x => new { x.BancoCode, x.CuentaBancariaNumero })
                .HasPrincipalKey(x => new { x.BankCode, x.AccountNumber })
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.CuentaContableCode).IsRequired().HasColumnType("char(8)");
            builder.HasOne(x => x.CuentaContable).WithMany().HasForeignKey(x => x.CuentaContableCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.FechaEmision).IsRequired().HasColumnType("date");
            builder.Property(x => x.FechaAnulacion).HasColumnType("date");

            builder.Property(x => x.PlantaCode).IsRequired().HasColumnType("char(2)");
            builder.HasOne(x => x.Planta).WithMany().HasForeignKey(x => x.PlantaCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.PagarA).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Glosa).IsRequired().HasMaxLength(200);

            builder.Property(x => x.MonedaCode).IsRequired().HasColumnType("char(3)").HasDefaultValue("PEN");
            builder.Property(x => x.TipoCambio).IsRequired().HasColumnType("decimal(18,4)").HasDefaultValue(1m);
            builder.Property(x => x.TotalSol).IsRequired().HasColumnType("decimal(24,2)").HasDefaultValue(0);
            builder.Property(x => x.TotalDol).IsRequired().HasColumnType("decimal(24,2)").HasDefaultValue(0);

            builder.Property(x => x.AsientoCancelacionCode).HasColumnType("char(13)");
            builder.Property(x => x.AsientoAnulacionCode).HasColumnType("char(13)");

            builder.Property(x => x.Estado).IsRequired().HasConversion<int>();
            builder.Property(x => x.ComprobanteCajaBancosImpreso).IsRequired().HasDefaultValue(false);

            builder.Property(x => x.CreatedBy).HasMaxLength(250);
            builder.Property(x => x.UpdatedBy).HasMaxLength(250);
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasIndex(x => x.Estado);
            builder.HasIndex(x => x.FechaEmision);
            builder.HasIndex(x => new { x.BancoCode, x.NumeroCheque });

            builder.HasMany(x => x.Lineas)
                .WithOne(x => x.Cheque)
                .HasForeignKey(x => x.ChequeCode)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class ChequeVarioLineaConfiguration : IEntityTypeConfiguration<ChequeVarioLinea>
    {
        public void Configure(EntityTypeBuilder<ChequeVarioLinea> builder)
        {
            builder.ToTable("ChequesVariosLineas", schema: "contabilidad");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ChequeCode).IsRequired().HasColumnType("char(10)");
            builder.Property(x => x.Item).IsRequired();

            builder.Property(x => x.CuentaContableCode).IsRequired().HasColumnType("char(8)");
            builder.HasOne(x => x.CuentaContable).WithMany().HasForeignKey(x => x.CuentaContableCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.AnexoTipoCode).HasColumnType("char(3)");
            builder.Property(x => x.AnexoCode).HasColumnType("char(5)");

            builder.Property(x => x.Descripcion).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Fecha).IsRequired().HasColumnType("date");
            builder.Property(x => x.MontoSol).IsRequired().HasColumnType("decimal(24,2)").HasDefaultValue(0);
            builder.Property(x => x.MontoDol).IsRequired().HasColumnType("decimal(24,2)").HasDefaultValue(0);
            builder.Property(x => x.TipoCambio).IsRequired().HasColumnType("decimal(18,4)").HasDefaultValue(0m);
            builder.Property(x => x.DiferenciaSol).IsRequired().HasColumnType("decimal(24,2)").HasDefaultValue(0);

            builder.Property(x => x.ComprobantePagoCode).IsRequired().HasColumnType("char(2)").HasDefaultValue("00");
            builder.Property(x => x.NumeroDocumento).HasColumnType("char(15)");
            builder.Property(x => x.ProveedorCode).HasColumnType("char(5)");
            builder.Property(x => x.CajaChicaCode).HasColumnType("char(5)");

            builder.HasIndex(x => new { x.ChequeCode, x.Item });
        }
    }
}
