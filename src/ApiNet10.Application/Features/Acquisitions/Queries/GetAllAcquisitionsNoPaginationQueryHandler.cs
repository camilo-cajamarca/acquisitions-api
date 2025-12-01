using ApiNet10.Application.DTOs;
using ApiNet10.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Queries;

public class GetAllAcquisitionsNoPaginationQueryHandler : IRequestHandler<GetAllAcquisitionsNoPaginationQuery, IEnumerable<AcquisitionResponseDto>>
{
    private readonly IAcquisitionRepository _repository;
    private readonly IMapper _mapper;

    public GetAllAcquisitionsNoPaginationQueryHandler(IAcquisitionRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AcquisitionResponseDto>> Handle(GetAllAcquisitionsNoPaginationQuery request, CancellationToken cancellationToken)
    {
        var acquisitions = await _repository.GetAllCreatedAsync();
        return _mapper.Map<IEnumerable<AcquisitionResponseDto>>(acquisitions);
    }
}
