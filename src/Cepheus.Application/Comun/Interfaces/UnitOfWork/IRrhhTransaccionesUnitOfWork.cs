using Cepheus.Domain.Rrhh.Transacciones;

namespace Cepheus.Application.Comun.Interfaces.UnitOfWork
{
    public interface IRrhhTransaccionesUnitOfWork
    {
        IRepository<HorarioSemanaTrabajador> HorariosSemanaTrabajador { get; }
    }
}
