using UnitConversion.Domain.ValueObjects;

namespace UnitConversion.Domain.Interfaces;


public interface IUnitConverter
{
    ConversionResult Convert(ConversionRequest request);
}
