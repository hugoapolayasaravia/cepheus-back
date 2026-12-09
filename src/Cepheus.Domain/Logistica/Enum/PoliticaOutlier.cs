namespace Cepheus.Domain.Logistica.Enum;

/// <summary>
/// Política para depurar valores extremos del lead time real (aplica cuando hay más de 4 compras):
///   A = descarta el máximo, B = descarta el mínimo, C = descarta ambos, D = usa todos.
/// </summary>
public enum PoliticaOutlier
{
    A,
    B,
    C,
    D
}
