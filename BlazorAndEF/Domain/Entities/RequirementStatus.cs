namespace BlazorAndEF.Domain.Entities;

public class RequirementStatus : AuditableEntity
{
    public int RequirementStatusId { get; set; }
    public Guid RequirementStatusGuid { get; set; }
    public string Name { get; set; } = string.Empty;
}