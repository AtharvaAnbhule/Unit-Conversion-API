using UnitConversion.Application.DTOs;

namespace UnitConversion.Application.Interfaces;


public interface IConversionService
{
    Task<ConversionResponseDto> ConvertAsync(ConversionRequestDto request, CancellationToken cancellationToken = default);
}
