using ApiNet10.Application.Interfaces;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Commands;

public class DeactivateAcquisitionCommandHandler : IRequestHandler<DeactivateAcquisitionCommand, bool>
{
    private readonly IAcquisitionService _service;

    public DeactivateAcquisitionCommandHandler(IAcquisitionService service)
    {
        _service = service;
    }

    public async Task<bool> Handle(DeactivateAcquisitionCommand request, CancellationToken cancellationToken)
    {
        return await _service.DeactivateAsync(request.Id);
    }
}
