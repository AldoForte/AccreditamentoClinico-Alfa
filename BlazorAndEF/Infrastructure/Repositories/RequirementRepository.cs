using BlazorAndEF.Domain.Entities;
using BlazorAndEF.Domain.Interfaces;
using BlazorAndEF.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
  
namespace BlazorAndEF.Infrastructure.Repositories;   

public class RequirementRepository : Repository<Requirement>, IRequirementRepository
{                                                                                                                                                                                                 
    public RequirementRepository(AppDbContext context) : base(context)
    {
    }
    
    public async Task<IEnumerable<Requirement>> GetBySectionIdAsync(int sectionId)
    {
        return await _context.Requirements
            .Where(r => r.SectionId == sectionId)
            .ToListAsync();
    }                                                                                                                                                                               

    public async Task<Requirement?> GetWithDocumentsByIdAsync(int requirementId)
    {
        return await _context.Requirements
            .Include(r => r.Documents)
            .FirstOrDefaultAsync(r => r.RequirementId == requirementId);
    }         
}
