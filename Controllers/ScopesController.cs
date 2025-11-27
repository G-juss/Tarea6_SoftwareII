using DiLifetimesDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiLifetimesDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScopesController : ControllerBase
{
    private readonly IScopedService _requestScopedService;
    private readonly IServiceProvider _serviceProvider;

    public ScopesController(IScopedService scopedService, IServiceProvider serviceProvider)
    {
        _requestScopedService = scopedService;
        _serviceProvider = serviceProvider;
    }

    [HttpGet("compare")]
    public IActionResult CompareScopes()
    {

        var requestScopedId = _requestScopedService.GetId();


        string manualScopedId;
        using (var scope = _serviceProvider.CreateScope())
        {
            var manualScopedService = scope.ServiceProvider.GetRequiredService<IScopedService>();
            manualScopedId = manualScopedService.GetId();
        }

        var result = new
        {
            RequestScopedId = requestScopedId,
            ManualScopedId = manualScopedId,
            AreEqual = requestScopedId == manualScopedId
        };

        return Ok(result);
    }
}