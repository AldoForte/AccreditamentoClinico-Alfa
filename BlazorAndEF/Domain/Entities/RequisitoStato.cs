namespace BlazorAndEF.Domain.Entities;

public class RequisitoStato: AuditableEntity
{
    public int RequisitoStatoId { get; set; }
    public Guid RequisitoStatoGuid { get; set; }
    public string Nome { get; set; } = string.Empty;
}