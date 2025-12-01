using ApiNet10.Domain.Common;
using ApiNet10.Application.DTOs;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Queries;

public class GetAllAcquisitionsQuery : IRequest<PagedResult<AcquisitionResponseDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? Unit { get; set; }
    public string? ServiceType { get; set; }
    public string? Provider { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
