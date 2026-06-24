namespace BlazorAndEF.Domain.Entities;

public class Activity : AuditableEntity
{
    public int ActivityId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? PriorityId { get; set; }
    public Priority? Priority { get; set; }
    public DateTime Date { get; set; }
    public int RequirementId { get; set; }
    public Requirement Requirement { get; set; } = null!;
}
