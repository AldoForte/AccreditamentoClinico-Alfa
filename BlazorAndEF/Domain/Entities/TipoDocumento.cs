namespace BlazorAndEF.Domain.Entities;

public class TipoDocumento: AuditableEntity
{
    public int TipoDocumentoId { get; set; }
    public Guid TipoDocumentoGuid { get; set; }
    public string Nome { get; set; } = string.Empty;
}