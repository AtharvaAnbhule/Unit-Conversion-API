namespace UnitConversion.Domain.Exceptions;


public sealed class InvalidUnitException : Exception
{
    public InvalidUnitException(string unitName)
        : base($"Unit '{unitName}' is invalid or unsupported.")
    {
    }
}
