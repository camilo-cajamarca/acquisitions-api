using ApiNet10.Application.DTOs;
using FluentValidation;

namespace ApiNet10.Application.Validators;

public class CreateAcquisitionValidator : AbstractValidator<CreateAcquisitionDto>
{
    public CreateAcquisitionValidator()
    {
        RuleFor(x => x.Budget)
            .GreaterThan(0)
            .WithMessage("El presupuesto debe ser mayor a 0");

        RuleFor(x => x.Unit)
            .NotEmpty()
            .WithMessage("La unidad es requerida")
            .MaximumLength(200)
            .WithMessage("La unidad no puede exceder 200 caracteres");

        RuleFor(x => x.ServiceType)
            .NotEmpty()
            .WithMessage("El tipo de bien o servicio es requerido")
            .MaximumLength(200)
            .WithMessage("El tipo de bien o servicio no puede exceder 200 caracteres");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("La cantidad debe ser mayor a 0");

        RuleFor(x => x.UnitValue)
            .GreaterThan(0)
            .WithMessage("El valor unitario debe ser mayor a 0");

        RuleFor(x => x.AcquisitionDate)
            .LessThanOrEqualTo(DateTime.Now)
            .WithMessage("La fecha de adquisición no puede ser futura");

        RuleFor(x => x.Provider)
            .NotEmpty()
            .WithMessage("El proveedor es requerido")
            .MaximumLength(200)
            .WithMessage("El proveedor no puede exceder 200 caracteres");

        RuleFor(x => x.Documentation)
            .NotEmpty()
            .WithMessage("La documentación es requerida")
            .MaximumLength(500)
            .WithMessage("La documentación no puede exceder 500 caracteres");
    }
}
