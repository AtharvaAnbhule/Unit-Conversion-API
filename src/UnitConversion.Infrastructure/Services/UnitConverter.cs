using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Interfaces;
using UnitConversion.Domain.ValueObjects;
using UnitConversion.Infrastructure.Factories;

namespace UnitConversion.Infrastructure.Services;


public sealed class UnitConverter : IUnitConverter
{
    private readonly IUnitRegistry _unitRegistry;
    private readonly ConversionStrategyFactory _strategyFactory;

    public UnitConverter(IUnitRegistry unitRegistry, ConversionStrategyFactory strategyFactory)
    {
        _unitRegistry = unitRegistry;
        _strategyFactory = strategyFactory;
    }

    public ConversionResult Convert(ConversionRequest request)
    {
        var fromUnit = _unitRegistry.GetUnit(request.FromUnit);
        var toUnit = _unitRegistry.GetUnit(request.ToUnit);

        if (fromUnit is null || toUnit is null)
        {
            throw new InvalidUnitException(request.FromUnit);
        }

        if (fromUnit.Category != toUnit.Category)
        {
            throw new UnsupportedConversionException(fromUnit.Category);
        }

        var strategy = _strategyFactory.Resolve(fromUnit.Category);
        return strategy.Convert(request, fromUnit, toUnit);
    }
}
