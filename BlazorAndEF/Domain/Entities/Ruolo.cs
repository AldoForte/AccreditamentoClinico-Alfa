namespace BlazorAndEF.Domain.Entities;

public class Ruolo: AuditableEntity
{
    public int RuoloId { get; set; }
    public Guid RuoloGuid { get; set; }
    public string Nome { get; set; } =  string.Empty;
}
