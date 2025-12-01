using ApiNet10.Application.DTOs;
using ApiNet10.Application.Interfaces;
using ApiNet10.Domain.Entities;
using ApiNet10.Domain.Interfaces;

namespace ApiNet10.Application.Services;

public class AcquisitionService : IAcquisitionService
{
    private readonly IAcquisitionRepository _repository;

    public AcquisitionService(IAcquisitionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AcquisitionResponseDto>> GetAllActiveAsync()
    {
        var acquisitions = await _repository.GetAllActiveAsync();
        return acquisitions.Select(MapToResponseDto);
    }

    public async Task<AcquisitionResponseDto?> GetByIdAsync(int id)
    {
        var acquisition = await _repository.GetByIdAsync(id);
        return acquisition == null ? null : MapToResponseDto(acquisition);
    }

    public async Task<IEnumerable<AcquisitionHistoryDto>> GetHistoryAsync(int acquisitionId)
    {
        var history = await _repository.GetHistoryAsync(acquisitionId);
        return history.Select(MapToHistoryDto);
    }

    public async Task<AcquisitionResponseDto> CreateAsync(CreateAcquisitionDto dto)
    {
        var acquisition = new Acquisition
        {
            Budget = dto.Budget,
            Unit = dto.Unit,
            ServiceType = dto.ServiceType,
            Quantity = dto.Quantity,
            UnitValue = dto.UnitValue,
            AcquisitionDate = dto.AcquisitionDate,
            Provider = dto.Provider,
            Documentation = dto.Documentation
        };

        var created = await _repository.CreateAsync(acquisition);
        return MapToResponseDto(created);
    }

    public async Task<AcquisitionResponseDto?> UpdateAsync(int id, UpdateAcquisitionDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            return null;

        existing.Budget = dto.Budget;
        existing.Unit = dto.Unit;
        existing.ServiceType = dto.ServiceType;
        existing.Quantity = dto.Quantity;
        existing.UnitValue = dto.UnitValue;
        existing.AcquisitionDate = dto.AcquisitionDate;
        existing.Provider = dto.Provider;
        existing.Documentation = dto.Documentation;

        var updated = await _repository.UpdateAsync(existing);
        return MapToResponseDto(updated);
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        return await _repository.DeactivateAsync(id);
    }

    private static AcquisitionResponseDto MapToResponseDto(Acquisition acquisition)
    {
        return new AcquisitionResponseDto
        {
            Id = acquisition.Id,
            Budget = acquisition.Budget,
            Unit = acquisition.Unit,
            ServiceType = acquisition.ServiceType,
            Quantity = acquisition.Quantity,
            UnitValue = acquisition.UnitValue,
            TotalValue = acquisition.TotalValue,
            AcquisitionDate = acquisition.AcquisitionDate,
            Provider = acquisition.Provider,
            Documentation = acquisition.Documentation,
            IsActive = acquisition.IsActive,
            CreatedAt = acquisition.CreatedAt,
            UpdatedAt = acquisition.UpdatedAt
        };
    }

    private static AcquisitionHistoryDto MapToHistoryDto(AcquisitionHistory history)
    {
        return new AcquisitionHistoryDto
        {
            Id = history.Id,
            AcquisitionId = history.AcquisitionId,
            Budget = history.Budget,
            Unit = history.Unit,
            ServiceType = history.ServiceType,
            Quantity = history.Quantity,
            UnitValue = history.UnitValue,
            TotalValue = history.TotalValue,
            AcquisitionDate = history.AcquisitionDate,
            Provider = history.Provider,
            Documentation = history.Documentation,
            ChangeDate = history.ChangeDate,
            ChangeType = history.ChangeType
        };
    }
}
