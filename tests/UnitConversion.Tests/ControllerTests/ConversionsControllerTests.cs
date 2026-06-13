using Microsoft.AspNetCore.Mvc;
using UnitConversion.API.Controllers;
using UnitConversion.Application.DTOs;
using UnitConversion.Application.Services;
using UnitConversion.Domain.Interfaces;
using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Factories;
using UnitConversion.Infrastructure.Registries;
using UnitConversion.Infrastructure.Services;

namespace UnitConversion.Tests.ControllerTests;

public sealed class ConversionsControllerTests
{
    [Fact]
    public async Task Post_ShouldReturnOk_WithConvertedValue()
    {
        var registry = new UnitRegistry();
        var factory = new ConversionStrategyFactory(new IConversionStrategy[]
        {
            new LengthConversionStrategy(),
            new WeightConversionStrategy(),
            new TemperatureConversionStrategy()
        });
        var service = new ConversionService(new UnitConverter(registry, factory));
        var controller = new ConversionsController(service);

        var result = await controller.Post(new ConversionRequestDto { Value = 100, FromUnit = "meter", ToUnit = "foot" }, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ConversionResponseDto>(okResult.Value);

        Assert.Equal(328.084, response.ConvertedValue, 3);
    }
}
