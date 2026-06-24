namespace BlazorAndEF.Domain.Entities;

public class Company : AuditableEntity
{
    public int CompanyId { get; set; }
    public Guid CompanyGuid { get; set; }
    public string BusinessName { get; set; } = string.Empty;
}