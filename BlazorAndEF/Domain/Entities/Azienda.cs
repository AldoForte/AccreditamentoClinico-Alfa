namespace BlazorAndEF.Domain.Entities;

public class Azienda: AuditableEntity
{
    public int AziendaId { get; set; }
    public Guid AziendaGuid { get; set; }
    public string RagioneSociale { get; set; } = string.Empty;
    
}