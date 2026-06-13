using Microsoft.AspNetCore.Mvc;

namespace UnitConversion.API.Controllers;


[ApiController]
[Route("[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "Healthy", timestamp = DateTimeOffset.UtcNow });
}
