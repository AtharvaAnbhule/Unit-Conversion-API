using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Interfaces;
using UnitConversion.Domain.ValueObjects;

namespace UnitConversion.Infrastructure.Converters;


public sealed class TemperatureConversionStrategy : IConversionStrategy
{
    public UnitCategory Category => UnitCategory.Temperature;

    public ConversionResult Convert(ConversionRequest request, UnitDefinition fromUnit, UnitDefinition toUnit)
    {
        var celsius = fromUnit.Name.ToLowerInvariant() switch
        {
            "celsius" => request.Value,
            "fahrenheit" => (request.Value - 32.0) * 5.0 / 9.0,
            "kelvin" => request.Value - 273.15,
            _ => throw new ArgumentOutOfRangeException(nameof(fromUnit))
        };

        var converted = toUnit.Name.ToLowerInvariant() switch
        {
            "celsius" => celsius,
            "fahrenheit" => celsius * 9.0 / 5.0 + 32.0,
            "kelvin" => celsius + 273.15,
            _ => throw new ArgumentOutOfRangeException(nameof(toUnit))
        };

        return new ConversionResult(request.Value, request.FromUnit, request.ToUnit, converted, Category);
    }
}
