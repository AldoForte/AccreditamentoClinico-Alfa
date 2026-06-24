namespace BlazorAndEF.Domain.Entities;

public class Role : AuditableEntity
{
    public int RoleId { get; set; }
    public Guid RoleGuid { get; set; }
    public string Name { get; set; } = string.Empty;
}