using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Rrhh.Transacciones;
using Cepheus.Infrastructure.Persistence.ApplicationDbContexts;
using Cepheus.Infrastructure.Persistence.Repositories;

namespace Cepheus.Infrastructure.Persistence.UnitOfWorks.Rrhh
{
    public sealed class RrhhTransaccionesUnitOfWork
        : IRrhhTransaccionesUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public RrhhTransaccionesUnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        private IRepository<HorarioSemanaTrabajador>? _horariosSemanaTrabajador;
        public IRepository<HorarioSemanaTrabajador> HorariosSemanaTrabajador => _horariosSemanaTrabajador ??= new Repository<HorarioSemanaTrabajador>(_context);

        private IRepository<AsistenciaDia>? _asistenciaDias;
        public IRepository<AsistenciaDia> AsistenciaDias => _asistenciaDias ??= new Repository<AsistenciaDia>(_context);

        private IRepository<HorasSemanaTrabajador>? _horasSemanaTrabajador;
        public IRepository<HorasSemanaTrabajador> HorasSemanaTrabajador => _horasSemanaTrabajador ??= new Repository<HorasSemanaTrabajador>(_context);

        private IRepository<PlanillaConceptoFormula>? _planillaConceptosFormulas;
        public IRepository<PlanillaConceptoFormula> PlanillaConceptosFormulas => _planillaConceptosFormulas ??= new Repository<PlanillaConceptoFormula>(_context);

        private IRepository<PlanillaNovedad>? _planillaNovedades;
        public IRepository<PlanillaNovedad> PlanillaNovedades => _planillaNovedades ??= new Repository<PlanillaNovedad>(_context);

        private IRepository<PlanillaTrabajador>? _planillasTrabajador;
        public IRepository<PlanillaTrabajador> PlanillasTrabajador => _planillasTrabajador ??= new Repository<PlanillaTrabajador>(_context);

        private IRepository<PlanillaCierre>? _planillaCierres;
        public IRepository<PlanillaCierre> PlanillaCierres => _planillaCierres ??= new Repository<PlanillaCierre>(_context);

        private IRepository<Gratificacion>? _gratificaciones;
        public IRepository<Gratificacion> Gratificaciones => _gratificaciones ??= new Repository<Gratificacion>(_context);

        private IRepository<GratificacionDetalle>? _gratificacionesDetalle;
        public IRepository<GratificacionDetalle> GratificacionesDetalle => _gratificacionesDetalle ??= new Repository<GratificacionDetalle>(_context);

        private IRepository<ProvisionBeneficio>? _provisiones;
        public IRepository<ProvisionBeneficio> ProvisionesBeneficios => _provisiones ??= new Repository<ProvisionBeneficio>(_context);

        private IRepository<ProvisionBeneficioDetalle>? _provisionesDetalle;
        public IRepository<ProvisionBeneficioDetalle> ProvisionesBeneficiosDetalle => _provisionesDetalle ??= new Repository<ProvisionBeneficioDetalle>(_context);

        private IRepository<Prestamo>? _prestamos;
        public IRepository<Prestamo> Prestamos => _prestamos ??= new Repository<Prestamo>(_context);

        private IRepository<PrestamoCuota>? _prestamoCuotas;
        public IRepository<PrestamoCuota> PrestamoCuotas => _prestamoCuotas ??= new Repository<PrestamoCuota>(_context);
    }
}
