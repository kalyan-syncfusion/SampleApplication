using Microsoft.AspNetCore.Mvc;
using PagerDutySample.Services;

namespace PagerDutySample.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly HealthService _healthService;

    public HealthController(HealthService healthService)
    {
        _healthService = healthService;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_healthService.GetStatus());
}
