using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Parámetro de configuración de la planificación de compras.
/// Legacy: dbo.pln_config. cod_parametro -> Code, des_parametro -> Descripcion, val_parametro -> Valor,
/// tip_dato -> TipoDato, des_grupo -> Grupo, ind_editable -> Editable ('S'/'N' => bool).
/// Reemplaza a pln_fn_get_parametro / pln_fn_get_parametro_dec: el motor lee todos los parámetros una sola vez por corrida.
/// </summary>
public class PlaniConfig : IAuditableEntity
{
    public string Code { get; set; } = default!;
    public string Descripcion { get; set; } = default!;
    public string Valor { get; set; } = default!;
    public string TipoDato { get; set; } = "string";
    public string? Grupo { get; set; }
    public bool Editable { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public byte[] RowVersion { get; set; } = default!;
}
