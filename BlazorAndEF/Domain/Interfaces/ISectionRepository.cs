using BlazorAndEF.Domain.Entities;

namespace BlazorAndEF.Domain.Interfaces;

public interface ISectionRepository: IRepository<Section>
{
    Task<IEnumerable<Section>> GetWithChildrenAsync(int parentId);
}