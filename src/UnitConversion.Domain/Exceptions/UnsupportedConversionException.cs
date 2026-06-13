using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Exceptions;


public sealed class UnsupportedConversionException : Exception
{
    public UnsupportedConversionException(UnitCategory category)
        : base($"The conversion category '{category}' is not supported by the configured strategy.")
    {
    }
}
