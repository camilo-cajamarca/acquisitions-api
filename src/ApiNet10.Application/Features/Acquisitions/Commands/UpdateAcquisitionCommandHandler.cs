using ApiNet10.Application.DTOs;
using ApiNet10.Application.Interfaces;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Commands;

public class UpdateAcquisitionCommandHandler : IRequestHandler<UpdateAcquisitionCommand, AcquisitionResponseDto?>
{
    private readonly IAcquisitionService _service;

    public UpdateAcquisitionCommandHandler(IAcquisitionService service)
    {
        _service = service;
    }

    public async Task<AcquisitionResponseDto?> Handle(UpdateAcquisitionCommand request, CancellationToken cancellationToken)
    {
        return await _service.UpdateAsync(request.Id, request.Dto);
    }
}
