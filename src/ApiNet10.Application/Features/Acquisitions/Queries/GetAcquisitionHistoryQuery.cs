using ApiNet10.Application.DTOs;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Queries;

public record GetAcquisitionHistoryQuery(int Id) : IRequest<IEnumerable<AcquisitionHistoryDto>>;
