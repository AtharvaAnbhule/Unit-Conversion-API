using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Interfaces;
using UnitConversion.Domain.ValueObjects;

namespace UnitConversion.Infrastructure.Converters;


public sealed class WeightConversionStrategy : IConversionStrategy
{
    public UnitCategory Category => UnitCategory.Weight;

    public ConversionResult Convert(ConversionRequest request, UnitDefinition fromUnit, UnitDefinition toUnit)
    {
        var convertedValue = request.Value * fromUnit.BaseFactor / toUnit.BaseFactor;

        return new ConversionResult(request.Value, request.FromUnit, request.ToUnit, convertedValue, Category);
    }
}
