using ApiNet10.Application.DTOs;
using ApiNet10.Domain.Common;
using ApiNet10.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Queries;

public class GetAllAcquisitionsQueryHandler : IRequestHandler<GetAllAcquisitionsQuery, PagedResult<AcquisitionResponseDto>>
{
    private readonly IAcquisitionRepository _repository;
    private readonly IMapper _mapper;

    public GetAllAcquisitionsQueryHandler(IAcquisitionRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<AcquisitionResponseDto>> Handle(GetAllAcquisitionsQuery request, CancellationToken cancellationToken)
    {
        var filterParams = new AcquisitionFilterParams
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            SearchTerm = request.SearchTerm,
            Unit = request.Unit,
            ServiceType = request.ServiceType,
            Provider = request.Provider,
            FromDate = request.FromDate,
            ToDate = request.ToDate
        };

        var pagedAcquisitions = await _repository.GetPagedAsync(filterParams);
        
        var dtos = _mapper.Map<IEnumerable<AcquisitionResponseDto>>(pagedAcquisitions.Items);
        
        return new PagedResult<AcquisitionResponseDto>(dtos, pagedAcquisitions.PageNumber, pagedAcquisitions.PageSize, pagedAcquisitions.TotalCount);
    }
}
