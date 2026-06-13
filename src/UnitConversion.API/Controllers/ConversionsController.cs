using Microsoft.AspNetCore.Mvc;
using UnitConversion.Application.DTOs;
using UnitConversion.Application.Interfaces;

namespace UnitConversion.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public sealed class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConversionsController(IConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    
    [HttpPost]
    [ProducesResponseType(typeof(ConversionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConversionResponseDto>> Post([FromBody] ConversionRequestDto request, CancellationToken cancellationToken)
    {
        var response = await _conversionService.ConvertAsync(request, cancellationToken);
        return Ok(response);
    }
}
