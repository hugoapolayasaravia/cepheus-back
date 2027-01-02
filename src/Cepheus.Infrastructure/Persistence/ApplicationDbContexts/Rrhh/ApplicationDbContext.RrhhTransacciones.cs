using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.ApplicationDbContexts;

public partial class ApplicationDbContext
{
    // Recursos Humanos - Transacciones
    public DbSet<HorarioSemanaTrabajador> HorariosSemanaTrabajador => Set<HorarioSemanaTrabajador>();
    public DbSet<AsistenciaDia> AsistenciaDias => Set<AsistenciaDia>();
    public DbSet<HorasSemanaTrabajador> HorasSemanaTrabajador => Set<HorasSemanaTrabajador>();
    public DbSet<PlanillaConceptoFormula> PlanillaConceptosFormulas => Set<PlanillaConceptoFormula>();
    public DbSet<PlanillaNovedad> PlanillaNovedades => Set<PlanillaNovedad>();
    public DbSet<PlanillaTrabajador> PlanillasTrabajador => Set<PlanillaTrabajador>();
    public DbSet<PlanillaCierre> PlanillaCierres => Set<PlanillaCierre>();
    public DbSet<ProvisionBeneficio> ProvisionesBeneficios => Set<ProvisionBeneficio>();
    public DbSet<Gratificacion> Gratificaciones => Set<Gratificacion>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<PrestamoCuota> PrestamosCuotas => Set<PrestamoCuota>();
}
