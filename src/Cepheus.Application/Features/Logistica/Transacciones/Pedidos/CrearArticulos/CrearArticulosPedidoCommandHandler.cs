using System.Text.RegularExpressions;
using Cepheus.Application.Comun.Helpers;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.CrearArticulos
{
    public class CrearArticulosPedidoCommandHandler : IRequestHandler<CrearArticulosPedidoCommand, CrearArticulosPedidoResponse>
    {
        /// <summary>Estados en los que el pedido ya no puede tomar artículos nuevos.</summary>
        private static readonly EstadoPedido[] NoAdmiten =
        {
            EstadoPedido.Anulado, EstadoPedido.Comprado, EstadoPedido.EntregaParcial, EstadoPedido.Cerrado
        };

        private readonly IUnitOfWork _uow;

        public CrearArticulosPedidoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CrearArticulosPedidoResponse> Handle(CrearArticulosPedidoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await _uow.ExecuteInTransactionAsync(
                    ct => EjecutarAsync(request, ct),
                    System.Data.IsolationLevel.ReadCommitted,
                    cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("El pedido cambió mientras se creaban los artículos. Ábralo de nuevo e intente otra vez.");
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException(
                    "No se pudieron guardar los artículos. Puede que otro usuario haya creado uno en la misma subfamilia al mismo tiempo: intente de nuevo.");
            }
        }

        private async Task<CrearArticulosPedidoResponse> EjecutarAsync(CrearArticulosPedidoCommand request, CancellationToken ct)
        {
            var planta = request.PlantaCode.Trim().ToUpperInvariant();
            var codigo = request.PedidoCode.Trim().ToUpperInvariant();

            var pedido = await _uow.Logistica.Transacciones.Pedidos.Query()
                             .Include(p => p.Detalles)
                             .FirstOrDefaultAsync(p => p.PlantaCode == planta && p.Code == codigo, ct)
                         ?? throw new KeyNotFoundException($"Pedido {planta}/{codigo} no encontrado.");

            if (NoAdmiten.Contains(pedido.EstadoPedido))
                throw new InvalidOperationException($"El pedido está en estado '{pedido.EstadoPedido}' y ya no admite crear artículos.");

            var resultados = new List<CrearArticuloLineaResultado>();
            // Artículos creados en esta misma operación (dos líneas con la misma descripción comparten el artículo).
            var nuevos = new Dictionary<string, (string Code, string Name, string Unidad)>();
            int creados = 0, vinculados = 0;

            foreach (var linea in request.Lineas.OrderBy(l => l.ItemNumber))
            {
                var det = pedido.Detalles.FirstOrDefault(d => d.ItemNumber == linea.ItemNumber)
                          ?? throw new KeyNotFoundException($"La línea {linea.ItemNumber} no existe en el pedido {codigo}.");

                if (!string.IsNullOrWhiteSpace(det.ArticuloCode))
                    throw new InvalidOperationException($"La línea {linea.ItemNumber} ya tiene artículo ({det.ArticuloCode.Trim()}).");

                var nombre = Regex.Replace(linea.Name.Trim(), @"\s+", " ");
                if (nombre.Length == 0 || nombre.Length > 80)
                    throw new InvalidOperationException($"Línea {linea.ItemNumber}: la descripción debe tener entre 1 y 80 caracteres.");
                var clave = nombre.ToLowerInvariant();

                string articuloCode, articuloName, unidad;
                var creado = false;

                if (nuevos.TryGetValue(clave, out var yaCreado))
                {
                    (articuloCode, articuloName, unidad) = yaCreado;
                }
                else
                {
                    // El maestro no admite dos artículos con el mismo nombre: si ya existe, se enlaza ese.
                    var existente = await _uow.Logistica.Maestros.Articulos.Query()
                        .AsNoTracking()
                        .Where(a => a.Name.ToLower() == clave)
                        .Select(a => new { a.Code, a.Name, a.UnidadMedidaCode, a.IsActive })
                        .FirstOrDefaultAsync(ct);

                    if (existente is not null)
                    {
                        if (!existente.IsActive)
                            throw new InvalidOperationException(
                                $"Línea {linea.ItemNumber}: ya existe el artículo {existente.Code.Trim()} con esa descripción, pero está inactivo. Actívelo en Maestros › Artículos.");

                        (articuloCode, articuloName, unidad) = (existente.Code.Trim(), existente.Name.Trim(), existente.UnidadMedidaCode.Trim());
                    }
                    else
                    {
                        var articulo = await CrearArticuloAsync(linea, nombre, ct);
                        (articuloCode, articuloName, unidad) = (articulo.Code, articulo.Name, articulo.UnidadMedidaCode);
                        nuevos[clave] = (articuloCode, articuloName, unidad);
                        creado = true;
                    }
                }

                det.ArticuloCode = articuloCode;
                det.DescripcionArticulo = articuloName;
                det.UnidadMedidaCode = unidad;

                if (creado) creados++; else vinculados++;
                resultados.Add(new CrearArticuloLineaResultado(linea.ItemNumber, articuloCode, articuloName, unidad, creado));
            }

            await _uow.SaveChangesAsync(ct);
            return new CrearArticulosPedidoResponse(creados, vinculados, resultados);
        }

        /// <summary>Misma regla que Maestros › Artículos: código = subfamilia + correlativo de 3 dígitos.</summary>
        private async Task<Articulo> CrearArticuloAsync(CrearArticuloLineaInput l, string nombre, CancellationToken ct)
        {
            var n = l.ItemNumber;
            var unidad = (l.UnidadMedidaCode ?? string.Empty).Trim().ToUpperInvariant();
            var subfamilia = (l.SubFamiliaCode ?? string.Empty).Trim().ToUpperInvariant();
            var tipo = (l.TipoArticuloCode ?? string.Empty).Trim().ToUpperInvariant();
            var plan = (l.PlanCode ?? string.Empty).Trim().ToUpperInvariant();

            if (subfamilia.Length == 0) throw new InvalidOperationException($"Línea {n}: debe seleccionar la subfamilia.");
            if (unidad.Length == 0) throw new InvalidOperationException($"Línea {n}: debe ingresar la unidad de medida.");
            if (l.AbcClass is null || !Enum.IsDefined(l.AbcClass.Value)) throw new InvalidOperationException($"Línea {n}: debe ingresar la prioridad de rotación (ABC).");
            if (tipo.Length == 0) throw new InvalidOperationException($"Línea {n}: debe ingresar el tipo de artículo.");
            if (plan.Length == 0) throw new InvalidOperationException($"Línea {n}: el plan no puede estar en blanco.");
            if (l.MinStock < 0 || l.MaxStock < 0) throw new InvalidOperationException($"Línea {n}: el stock mínimo y máximo no pueden ser negativos.");
            if (l.MaxStock < l.MinStock) throw new InvalidOperationException($"Línea {n}: el stock máximo no puede ser menor al stock mínimo.");
            if (l.LeadTimeDays < 0) throw new InvalidOperationException($"Línea {n}: el lead time no puede ser negativo.");

            if (!await _uow.Logistica.Catalogos.SubFamilias.Query().AnyAsync(s => s.Code == subfamilia, ct))
                throw new InvalidOperationException($"Línea {n}: la subfamilia {subfamilia} no existe.");
            if (!await _uow.Logistica.Catalogos.UnidadesMedida.Query().AnyAsync(u => u.Code == unidad, ct))
                throw new InvalidOperationException($"Línea {n}: la unidad de medida {unidad} no existe.");
            if (!await _uow.Logistica.Catalogos.TiposArticulo.Query().AnyAsync(t => t.Code == tipo, ct))
                throw new InvalidOperationException($"Línea {n}: el tipo de artículo {tipo} no existe.");
            if (!await _uow.Logistica.Catalogos.PlanesArticulo.Query().AnyAsync(p => p.Code == plan, ct))
                throw new InvalidOperationException($"Línea {n}: el plan {plan} no existe.");

            var code = await SequentialCodeGenerator.NextChildAsync(
                _uow.Logistica.Maestros.Articulos.Query().Select(a => a.Code),
                prefix: subfamilia,
                suffixLength: 3,
                entityLabel: "Artículos",
                ct);

            var articulo = new Articulo
            {
                Code = code,
                Name = nombre,
                UnidadMedidaCode = unidad,
                SubFamiliaCode = subfamilia,
                MinStock = l.MinStock,
                MaxStock = l.MaxStock,
                IncomingStock = 0,
                LeadTimeDays = l.LeadTimeDays,
                AbcClass = l.AbcClass!.Value,
                TipoArticuloCode = tipo,
                PlanCode = plan,
                Observations = string.Empty,
                IsAgreement = false,
                IsActive = true
            };

            await _uow.Logistica.Maestros.Articulos.AddAsync(articulo, ct);
            // Se guarda de inmediato para que el siguiente correlativo de la misma subfamilia ya lo vea.
            await _uow.SaveChangesAsync(ct);
            return articulo;
        }
    }
}
