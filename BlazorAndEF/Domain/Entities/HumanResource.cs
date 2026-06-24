namespace BlazorAndEF.Domain.Entities;

public class HumanResource : AuditableEntity
{
    public int HumanResourceId { get; set; }
    public Guid HumanResourceGuid { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public string Email { get; set; } = string.Empty;
    public bool Active { get; set; }
}
