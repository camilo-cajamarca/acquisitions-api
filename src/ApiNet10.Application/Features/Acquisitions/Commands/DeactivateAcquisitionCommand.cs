using MediatR;

namespace ApiNet10.Application.Features.Acquisitions.Commands;

public record DeactivateAcquisitionCommand(int Id) : IRequest<bool>;
