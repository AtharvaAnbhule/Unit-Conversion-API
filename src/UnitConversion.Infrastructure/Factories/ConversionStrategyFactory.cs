using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Interfaces;

namespace UnitConversion.Infrastructure.Factories;


public sealed class ConversionStrategyFactory
{
    private readonly IEnumerable<IConversionStrategy> _strategies;

    public ConversionStrategyFactory(IEnumerable<IConversionStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IConversionStrategy Resolve(UnitCategory category)
    {
        var strategy = _strategies.FirstOrDefault(x => x.Category == category)
            ?? throw new UnsupportedConversionException(category);

        return strategy;
    }
}
