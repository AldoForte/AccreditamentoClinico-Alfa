using BlazorAndEF.Domain.Entities;
using BlazorAndEF.Domain.Interfaces;
using BlazorAndEF.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
  
namespace BlazorAndEF.Infrastructure.Repositories;

public class SectionRepository : Repository<Section>, ISectionRepository
{
    public SectionRepository(AppDbContext context) : base(context)
    {
    }
    
    public async Task<IEnumerable<Section>> GetWithChildrenAsync(int parentId)
    {
        return await _context.Sections
            .Where(s => s.ParentSectionId == parentId)
            .Include(s => s.SubSections)
            .ToListAsync();                                                                                                                                                         
    }

}          