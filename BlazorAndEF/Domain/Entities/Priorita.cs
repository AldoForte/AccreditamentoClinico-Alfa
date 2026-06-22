namespace BlazorAndEF.Domain.Entities;

public class Priorita: AuditableEntity
{
    public int PrioritaId { get; set; }
    public int Livello { get; set; }
    public string Nome { get; set; }  =  string.Empty;
}