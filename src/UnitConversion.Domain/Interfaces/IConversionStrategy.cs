using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.ValueObjects;

namespace UnitConversion.Domain.Interfaces;


public interface IConversionStrategy
{
    UnitCategory Category { get; }

    ConversionResult Convert(ConversionRequest request, UnitDefinition fromUnit, UnitDefinition toUnit);
}
