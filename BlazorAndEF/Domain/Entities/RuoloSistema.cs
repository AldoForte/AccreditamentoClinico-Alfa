namespace BlazorAndEF.Domain.Entities;

public class RuoloSistema: AuditableEntity
{
    public int RuoloSistemaId { get; set; }
    public Guid RuoloSistemaGuid { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descrizione { get; set; } = string.Empty;
}