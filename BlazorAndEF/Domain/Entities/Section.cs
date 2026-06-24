namespace BlazorAndEF.Domain.Entities;



public class Section : AuditableEntity
{
    public int SectionId { get; set; }
    public Guid SectionGuid { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int? ParentSectionId { get; set; }
    public Section? ParentSection { get; set; }
    public List<Section> SubSections { get; set; } = [];
}
