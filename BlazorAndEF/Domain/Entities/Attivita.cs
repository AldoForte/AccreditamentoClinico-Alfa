namespace BlazorAndEF.Domain.Entities;

public class Attivita: AuditableEntity
{
    public int AttivitaId { get; set; }
    public string Descrizione { get; set; } = string.Empty;
    public int? PrioritaId { get; set; }
    public Priorita? Priorita { get; set; }
    public DateTime Data { get; set; }
    public int RequisitoId { get; set; }
    public Requisito Requisito { get; set; } = null!;
}
