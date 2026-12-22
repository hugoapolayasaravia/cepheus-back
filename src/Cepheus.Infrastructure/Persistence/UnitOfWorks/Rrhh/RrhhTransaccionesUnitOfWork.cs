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
    }
}
