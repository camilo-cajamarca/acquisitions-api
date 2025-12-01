using ApiNet10.Application.DTOs;
using ApiNet10.Application.Interfaces;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Queries;

public class GetAcquisitionHistoryQueryHandler : IRequestHandler<GetAcquisitionHistoryQuery, IEnumerable<AcquisitionHistoryDto>>
{
    private readonly IAcquisitionService _service;

    public GetAcquisitionHistoryQueryHandler(IAcquisitionService service)
    {
        _service = service;
    }

    public async Task<IEnumerable<AcquisitionHistoryDto>> Handle(GetAcquisitionHistoryQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetHistoryAsync(request.Id);
    }
}
