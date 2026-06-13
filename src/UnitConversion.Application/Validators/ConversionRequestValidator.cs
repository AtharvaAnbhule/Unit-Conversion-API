using FluentValidation;
using UnitConversion.Application.DTOs;
using UnitConversion.Domain.Interfaces;

namespace UnitConversion.Application.Validators;


public sealed class ConversionRequestValidator : AbstractValidator<ConversionRequestDto>
{
    private readonly IUnitRegistry _unitRegistry;

    public ConversionRequestValidator(IUnitRegistry unitRegistry)
    {
        _unitRegistry = unitRegistry;

        RuleFor(x => x.Value)
            .NotNull().WithMessage("Value is required.")
            .Must(v => !double.IsNaN(v) && !double.IsInfinity(v)).WithMessage("Value must be a finite number.");

        RuleFor(x => x.FromUnit)
            .NotEmpty().WithMessage("FromUnit is required.")
            .Must(unit => _unitRegistry.Exists(unit))
            .WithMessage("FromUnit is not a supported unit.");

        RuleFor(x => x.ToUnit)
            .NotEmpty().WithMessage("ToUnit is required.")
            .Must(unit => _unitRegistry.Exists(unit))
            .WithMessage("ToUnit is not a supported unit.");

        RuleFor(x => x)
            .Must(request =>
            {
                var from = _unitRegistry.GetUnit(request.FromUnit);
                var to = _unitRegistry.GetUnit(request.ToUnit);
                return from is not null && to is not null && from.Category == to.Category;
            })
            .WithMessage("FromUnit and ToUnit must belong to the same category.");
    }
}
