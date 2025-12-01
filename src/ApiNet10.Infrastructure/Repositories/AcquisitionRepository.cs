using ApiNet10.Infrastructure.Data;
using ApiNet10.Domain.Entities;
using ApiNet10.Domain.Common;
using ApiNet10.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiNet10.Infrastructure.Repositories;

public class AcquisitionRepository : IAcquisitionRepository
{
    private readonly ApplicationDbContext _context;

    public AcquisitionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Acquisition>> GetPagedAsync(AcquisitionFilterParams filterParams)
    {
        var query = _context.Acquisitions.AsQueryable();

        // Apply Search Term (checks multiple fields)
        if (!string.IsNullOrWhiteSpace(filterParams.SearchTerm))
        {
            var term = filterParams.SearchTerm.ToLower();
            query = query.Where(a => 
                a.Provider.ToLower().Contains(term) || 
                a.Unit.ToLower().Contains(term) || 
                a.ServiceType.ToLower().Contains(term) || 
                a.Documentation.ToLower().Contains(term));
        }

        // Apply Specific Filters
        if (!string.IsNullOrWhiteSpace(filterParams.Unit))
            query = query.Where(a => a.Unit == filterParams.Unit);

        if (!string.IsNullOrWhiteSpace(filterParams.ServiceType))
            query = query.Where(a => a.ServiceType == filterParams.ServiceType);

        if (!string.IsNullOrWhiteSpace(filterParams.Provider))
            query = query.Where(a => a.Provider == filterParams.Provider);

        if (filterParams.FromDate.HasValue)
            query = query.Where(a => a.AcquisitionDate >= filterParams.FromDate.Value);

        if (filterParams.ToDate.HasValue)
            query = query.Where(a => a.AcquisitionDate <= filterParams.ToDate.Value);

        // Get Total Count before pagination
        var totalCount = await query.CountAsync();

        // Apply Pagination
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((filterParams.PageNumber - 1) * filterParams.PageSize)
            .Take(filterParams.PageSize)
            .ToListAsync();

        return new PagedResult<Acquisition>(items, filterParams.PageNumber, filterParams.PageSize, totalCount);
    }

    public async Task<IEnumerable<Acquisition>> GetAllActiveAsync()
    {
        return await _context.Acquisitions
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Acquisition>> GetAllCreatedAsync()
    {
        return await _context.Acquisitions
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Acquisition?> GetByIdAsync(int id)
    {
        return await _context.Acquisitions
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<AcquisitionHistory>> GetHistoryAsync(int acquisitionId)
    {
        return await _context.AcquisitionHistory
            .Where(h => h.AcquisitionId == acquisitionId)
            .OrderByDescending(h => h.ChangeDate)
            .ToListAsync();
    }

    public async Task<Acquisition> CreateAsync(Acquisition acquisition)
    {
        // Calculate total value
        acquisition.TotalValue = acquisition.Quantity * acquisition.UnitValue;
        
        _context.Acquisitions.Add(acquisition);
        await _context.SaveChangesAsync();

        // Create history entry
        await RecordHistoryAsync(acquisition, "Created");

        return acquisition;
    }

    public async Task<Acquisition> UpdateAsync(Acquisition acquisition)
    {
        _context.Entry(acquisition).State = EntityState.Modified;
        
        // Recalculate total value just in case
        acquisition.TotalValue = acquisition.Quantity * acquisition.UnitValue;
        
        await _context.SaveChangesAsync();
        
        // Record history
        await RecordHistoryAsync(acquisition, "Updated");
        
        return acquisition;
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var acquisition = await _context.Acquisitions.FindAsync(id);
        if (acquisition == null)
            return false;

        acquisition.IsActive = !acquisition.IsActive;
        
        await _context.SaveChangesAsync();
        
        // Record history
        await RecordHistoryAsync(acquisition, acquisition.IsActive ? "Activated" : "Deactivated");
        
        return true;
    }

    private async Task RecordHistoryAsync(Acquisition acquisition, string changeType)
    {
        var history = new AcquisitionHistory
        {
            AcquisitionId = acquisition.Id,
            Budget = acquisition.Budget,
            Unit = acquisition.Unit,
            ServiceType = acquisition.ServiceType,
            Quantity = acquisition.Quantity,
            UnitValue = acquisition.UnitValue,
            TotalValue = acquisition.TotalValue,
            AcquisitionDate = acquisition.AcquisitionDate,
            Provider = acquisition.Provider,
            Documentation = acquisition.Documentation,
            ChangeDate = DateTime.UtcNow,
            ChangeType = changeType
        };

        _context.AcquisitionHistory.Add(history);
        await _context.SaveChangesAsync();
    }

    // Implement generic methods
    public async Task<IEnumerable<Acquisition>> GetAllAsync() => await GetAllActiveAsync();
    
    public async Task<Acquisition> AddAsync(Acquisition entity) => await CreateAsync(entity);
    
    async Task IRepository<Acquisition>.UpdateAsync(Acquisition entity) => await UpdateAsync(entity);
    
    public async Task DeleteAsync(Acquisition entity) => await DeactivateAsync(entity.Id);
}
