namespace BlazorAndEF.Domain.Entities;

public class Requisito: AuditableEntity
{
    public int RequisitoId { get; set; }
    public Guid RequisitoGuid { get; set; }
    public int SezioneId { get; set; }
    public Sezione Sezione { get; set; } = null!;
    public string Codice { get; set; } = string.Empty;
    public string Testo { get; set; } = string.Empty;
    public int? Autovalutazione { get; set; }
    public int? Verifica { get; set; }
    public List<Documento> Documenti { get; set; } = [];
    public DateOnly DataScadenza { get; set; }
    public string Annotazioni { get; set; } = string.Empty;
    public int? PrioritaId { get; set; }
    public int? RequisitoStatoId { get; set; }
    public RequisitoStato? RequisitoStato { get; set; }
    public Priorita? Priorita { get; set; }
    public List<Attivita> Attivita { get; set; } = [];
    public List<RisorsaUmana> RisorseUmane { get; set; } = [];
}