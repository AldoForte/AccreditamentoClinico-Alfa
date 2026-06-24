namespace BlazorAndEF.Domain.Entities;

public class Priority : AuditableEntity
{
    public int PriorityId { get; set; }
    public int Level { get; set; }
    public string Name { get; set; } = string.Empty;
}