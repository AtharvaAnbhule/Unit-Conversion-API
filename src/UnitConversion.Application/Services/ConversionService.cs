using UnitConversion.Application.DTOs;
using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Interfaces;
using UnitConversion.Domain.ValueObjects;

namespace UnitConversion.Application.Services;


public sealed class ConversionService : IConversionService
{
    private readonly IUnitConverter _unitConverter;

    public ConversionService(IUnitConverter unitConverter)
    {
        _unitConverter = unitConverter;
    }

    public Task<ConversionResponseDto> ConvertAsync(ConversionRequestDto request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var domainRequest = new ConversionRequest(request.Value, request.FromUnit, request.ToUnit);
        var result = _unitConverter.Convert(domainRequest);

        return Task.FromResult(new ConversionResponseDto
        {
            OriginalValue = result.OriginalValue,
            FromUnit = result.FromUnit,
            ToUnit = result.ToUnit,
            ConvertedValue = Math.Round(result.ConvertedValue, 6),
            Category = result.Category.ToString()
        });
    }
}
