namespace BlazorAndEF.Domain.Entities;

public class RisorsaUmana: AuditableEntity
{
    public int RisorsaUmanaId { get; set; }
    public Guid RisorsaUmanaGuid { get; set; }
    public string Cognome { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int RuoloId { get; set; }
    public Ruolo Ruolo { get; set; } = null!;
    public string Email { get; set; } = string.Empty;
    public bool Attivo { get; set; }
}
