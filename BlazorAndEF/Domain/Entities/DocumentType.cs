namespace BlazorAndEF.Domain.Entities;

public class DocumentType : AuditableEntity
{
    public int DocumentTypeId { get; set; }
    public Guid DocumentTypeGuid { get; set; }
    public string Name { get; set; } = string.Empty;
}