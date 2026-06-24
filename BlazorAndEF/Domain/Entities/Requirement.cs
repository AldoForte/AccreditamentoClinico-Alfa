namespace BlazorAndEF.Domain.Entities;

public class Requirement: AuditableEntity
{
    public int RequirementId { get; set; }
    public Guid RequirementGuid { get; set; }
    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? SelfAssessment { get; set; }
    public int? Verification { get; set; }
    public List<Document> Documents { get; set; } = [];
    public DateOnly ExpirationDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int? PriorityId { get; set; }
    public int? RequirementStatusId { get; set; }
    public RequirementStatus? RequirementStatus { get; set; }
    public Priority? Priority { get; set; }
    public List<Activity> Activities { get; set; } = [];
    public List<HumanResource> HumanResources { get; set; } = [];
}