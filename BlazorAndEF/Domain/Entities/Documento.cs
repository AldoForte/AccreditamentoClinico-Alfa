namespace BlazorAndEF.Domain.Entities;

public class Documento: AuditableEntity
{
    public int DocumentoId { get; set; }
    public Guid DocumentoGuid { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descrizione { get; set; } = string.Empty; 
    public string Path { get; set; } = string.Empty;
    public DateOnly ValidoDal { get; set; }
    public DateOnly ValidoAl { get; set; }
    public string EstensioneFile { get; set; } = string.Empty;
    public int TipoDocumentoId { get; set; }
    public TipoDocumento TipoDocumento { get; set; } = null!;
    public int RequisitoId { get; set; }
    public Requisito Requisito { get; set; } = null!;
}