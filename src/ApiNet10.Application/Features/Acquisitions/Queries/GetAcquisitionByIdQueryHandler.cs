using ApiNet10.Application.DTOs;
using ApiNet10.Application.Interfaces;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Queries;

public class GetAcquisitionByIdQueryHandler : IRequestHandler<GetAcquisitionByIdQuery, AcquisitionResponseDto?>
{
    private readonly IAcquisitionService _service;

    public GetAcquisitionByIdQueryHandler(IAcquisitionService service)
    {
        _service = service;
    }

    public async Task<AcquisitionResponseDto?> Handle(GetAcquisitionByIdQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetByIdAsync(request.Id);
    }
}
