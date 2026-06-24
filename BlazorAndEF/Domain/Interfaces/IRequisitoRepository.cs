using BlazorAndEF.Domain.Entities;

namespace BlazorAndEF.Domain.Interfaces;

public interface IRequirementRepository: IRepository<Requirement>
{
    Task<IEnumerable<Requirement>> GetBySectionIdAsync(int sectionId);
    Task<Requirement?> GetWithDocumentsByIdAsync(int requirementId);
    
}