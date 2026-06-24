namespace BlazorAndEF.Domain.Entities;

public class Document: AuditableEntity
{
    public int DocumentId { get; set; }
    public Guid DocumentGuid { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    public string FileExtension { get; set; } = string.Empty;
    public int DocumentTypeId { get; set; }
    public DocumentType DocumentType { get; set; } = null!;
    public int RequirementId { get; set; }
    public Requirement Requirement { get; set; } = null!;
}