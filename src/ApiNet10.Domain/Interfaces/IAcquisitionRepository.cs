using ApiNet10.Domain.Common;
using ApiNet10.Domain.Entities;

namespace ApiNet10.Domain.Interfaces;

public interface IAcquisitionRepository : IRepository<Acquisition>
{
    Task<PagedResult<Acquisition>> GetPagedAsync(AcquisitionFilterParams filterParams);
    Task<IEnumerable<Acquisition>> GetAllActiveAsync();
    Task<IEnumerable<Acquisition>> GetAllCreatedAsync();
    Task<IEnumerable<AcquisitionHistory>> GetHistoryAsync(int acquisitionId);
    Task<Acquisition> CreateAsync(Acquisition acquisition);
    new Task<Acquisition> UpdateAsync(Acquisition acquisition);
    Task<bool> DeactivateAsync(int id);
}
