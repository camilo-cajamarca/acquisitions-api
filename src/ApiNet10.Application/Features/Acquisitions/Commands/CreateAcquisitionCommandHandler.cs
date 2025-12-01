using ApiNet10.Application.DTOs;
using ApiNet10.Application.Interfaces;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Commands;

public class CreateAcquisitionCommandHandler : IRequestHandler<CreateAcquisitionCommand, AcquisitionResponseDto>
{
    private readonly IAcquisitionService _service;

    public CreateAcquisitionCommandHandler(IAcquisitionService service)
    {
        _service = service;
    }

    public async Task<AcquisitionResponseDto> Handle(CreateAcquisitionCommand request, CancellationToken cancellationToken)
    {
        return await _service.CreateAsync(request.Dto);
    }
}
