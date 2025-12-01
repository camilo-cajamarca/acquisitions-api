using ApiNet10.Application.DTOs;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Queries;

public class GetAllAcquisitionsNoPaginationQuery : IRequest<IEnumerable<AcquisitionResponseDto>>
{
}
