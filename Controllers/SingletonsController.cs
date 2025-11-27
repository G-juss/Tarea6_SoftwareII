using DiLifetimesDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiLifetimesDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SingletonsController : ControllerBase
{
    private readonly ISafeSingletonService _safeSingletonService;

    public SingletonsController(ISafeSingletonService safeSingletonService)
    {
        _safeSingletonService = safeSingletonService;
    }

    [HttpGet("safe-scoped")]
    public IActionResult GetSafeScoped()
    {
        var scopedId = _safeSingletonService.GetScopedId();
        
        var result = new
        {
            ScopedIdFromSingleton = scopedId,
            Message = "Este Scoped ID fue resuelto correctamente desde un Singleton usando un scope manual"
        };

        return Ok(result);
    }
}