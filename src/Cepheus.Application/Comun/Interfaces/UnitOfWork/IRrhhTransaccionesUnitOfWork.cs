using Cepheus.Domain.Rrhh.Transacciones;

namespace Cepheus.Application.Comun.Interfaces.UnitOfWork
{
    public interface IRrhhTransaccionesUnitOfWork
    {
        IRepository<HorarioSemanaTrabajador> HorariosSemanaTrabajador { get; }
        IRepository<AsistenciaDia> AsistenciaDias { get; }
        IRepository<HorasSemanaTrabajador> HorasSemanaTrabajador { get; }
        IRepository<PlanillaConceptoFormula> PlanillaConceptosFormulas { get; }
        IRepository<PlanillaNovedad> PlanillaNovedades { get; }
        IRepository<PlanillaTrabajador> PlanillasTrabajador { get; }
        IRepository<PlanillaCierre> PlanillaCierres { get; }
        IRepository<ProvisionBeneficio> ProvisionesBeneficios { get; }
        IRepository<ProvisionBeneficioDetalle> ProvisionesBeneficiosDetalle { get; }
        IRepository<Gratificacion> Gratificaciones { get; }
        IRepository<GratificacionDetalle> GratificacionesDetalle { get; }
        IRepository<Prestamo> Prestamos { get; }
        IRepository<PrestamoCuota> PrestamoCuotas { get; }
    }
}
