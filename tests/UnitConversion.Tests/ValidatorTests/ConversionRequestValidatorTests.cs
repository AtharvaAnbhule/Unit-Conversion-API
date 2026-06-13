using FluentValidation.TestHelper;
using UnitConversion.Application.DTOs;
using UnitConversion.Application.Validators;
using UnitConversion.Infrastructure.Registries;

namespace UnitConversion.Tests.ValidatorTests;

public sealed class ConversionRequestValidatorTests
{
    private readonly ConversionRequestValidator _validator = new(new UnitRegistry());

    [Fact]
    public void Validator_ShouldFail_WhenValueIsNaN()
    {
        var request = new ConversionRequestDto { Value = double.NaN, FromUnit = "meter", ToUnit = "foot" };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Value)
            .WithErrorMessage("Value must be a finite number.");
    }

    [Fact]
    public void Validator_ShouldFail_WhenUnitsAreInvalid()
    {
        var request = new ConversionRequestDto { Value = 1, FromUnit = "unknown", ToUnit = "meter" };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.FromUnit)
            .WithErrorMessage("FromUnit is not a supported unit.");
    }

    [Fact]
    public void Validator_ShouldFail_WhenUnitsBelongToDifferentCategories()
    {
        var request = new ConversionRequestDto { Value = 1, FromUnit = "meter", ToUnit = "kilogram" };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x)
            .WithErrorMessage("FromUnit and ToUnit must belong to the same category.");
    }
}
