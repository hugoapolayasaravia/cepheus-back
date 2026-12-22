using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.ApplicationDbContexts;

public partial class ApplicationDbContext
{
    // Recursos Humanos - Transacciones
    public DbSet<HorarioSemanaTrabajador> HorariosSemanaTrabajador => Set<HorarioSemanaTrabajador>();
}
