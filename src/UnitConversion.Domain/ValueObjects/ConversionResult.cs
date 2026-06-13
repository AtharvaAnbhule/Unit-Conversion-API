using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.ValueObjects;


public sealed record ConversionResult(
    double OriginalValue,
    string FromUnit,
    string ToUnit,
    double ConvertedValue,
    UnitCategory Category);
