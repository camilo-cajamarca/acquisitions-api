using ApiNet10.Application.DTOs;
using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Commands;

public record CreateAcquisitionCommand(CreateAcquisitionDto Dto) : IRequest<AcquisitionResponseDto>;
