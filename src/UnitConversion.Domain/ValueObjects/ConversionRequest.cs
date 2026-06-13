namespace UnitConversion.Domain.ValueObjects;


public sealed record ConversionRequest(double Value, string FromUnit, string ToUnit);
