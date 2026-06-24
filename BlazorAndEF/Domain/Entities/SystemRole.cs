namespace BlazorAndEF.Domain.Entities;

public class SystemRole : AuditableEntity
{
    public int SystemRoleId { get; set; }
    public Guid SystemRoleGuid { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}