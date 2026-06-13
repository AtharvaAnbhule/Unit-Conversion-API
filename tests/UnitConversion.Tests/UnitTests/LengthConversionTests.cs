using UnitConversion.Domain.Interfaces;
using UnitConversion.Domain.ValueObjects;
using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Factories;
using UnitConversion.Infrastructure.Registries;
using UnitConversion.Infrastructure.Services;

namespace UnitConversion.Tests.UnitTests;

public sealed class LengthConversionTests
{
    [Fact]
    public void Convert_MeterToFoot_ReturnsExpectedValue()
    {
        var registry = new UnitRegistry();
        var factory = new ConversionStrategyFactory(new IConversionStrategy[]
        {
            new LengthConversionStrategy(),
            new WeightConversionStrategy(),
            new TemperatureConversionStrategy()
        });
        var converter = new UnitConverter(registry, factory);

        var result = converter.Convert(new ConversionRequest(1, "meter", "foot"));

        Assert.Equal(3.28084, result.ConvertedValue, 5);
    }
}
