using ApiNet10.Application.DTOs;

namespace ApiNet10.Application.Interfaces;

public interface IAcquisitionService
{
    Task<IEnumerable<AcquisitionResponseDto>> GetAllActiveAsync();
    Task<AcquisitionResponseDto?> GetByIdAsync(int id);
    Task<IEnumerable<AcquisitionHistoryDto>> GetHistoryAsync(int acquisitionId);
    Task<AcquisitionResponseDto> CreateAsync(CreateAcquisitionDto dto);
    Task<AcquisitionResponseDto?> UpdateAsync(int id, UpdateAcquisitionDto dto);
    Task<bool> DeactivateAsync(int id);
}
