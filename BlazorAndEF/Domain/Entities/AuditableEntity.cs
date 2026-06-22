namespace BlazorAndEF.Domain.Entities;

public abstract class AuditableEntity
{
    public DateTime CreatoIl { get; set; }
    public int CreatoDaId  {get; set; }
    public DateTime? ModificatoIl { get; set; }
    public int? ModificatoDaId { get; set; }
    public DateTime? EliminatoIl { get; set; }
    public int? EliminatoDaId { get; set; }
}