namespace Cepheus.Application.Comun.Models
{
    /// <summary>Archivo adjunto de un correo (nombre, tipo MIME y contenido).</summary>
    public record EmailAttachment(string FileName, string ContentType, byte[] Content);
}
