using UnitConversion.Domain.Interfaces;
using UnitConversion.Domain.ValueObjects;
using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Factories;
using UnitConversion.Infrastructure.Registries;
using UnitConversion.Infrastructure.Services;

namespace UnitConversion.Tests.UnitTests;

public sealed class TemperatureConversionTests
{
    [Fact]
    public void Convert_CelsiusToFahrenheit_ReturnsExpectedValue()
    {
        var registry = new UnitRegistry();
        var factory = new ConversionStrategyFactory(new IConversionStrategy[]
        {
            new LengthConversionStrategy(),
            new WeightConversionStrategy(),
            new TemperatureConversionStrategy()
        });
        var converter = new UnitConverter(registry, factory);

        var result = converter.Convert(new ConversionRequest(0, "celsius", "fahrenheit"));

        Assert.Equal(32.0, result.ConvertedValue, 5);
    }
}
