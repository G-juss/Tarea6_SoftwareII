using DiLifetimesDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiLifetimesDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiagnosticsController : ControllerBase
{
    private readonly ITransientService _transient1;
    private readonly ITransientService _transient2;
    private readonly IScopedService _scoped1;
    private readonly IScopedService _scoped2;
    private readonly ISingletonService _singleton1;
    private readonly ISingletonService _singleton2;

    public DiagnosticsController(
        ITransientService transient1,
        ITransientService transient2,
        IScopedService scoped1,
        IScopedService scoped2,
        ISingletonService singleton1,
        ISingletonService singleton2)
    {
        _transient1 = transient1;
        _transient2 = transient2;
        _scoped1 = scoped1;
        _scoped2 = scoped2;
        _singleton1 = singleton1;
        _singleton2 = singleton2;
    }

    [HttpGet("lifetimes")]
    public IActionResult GetLifetimes()
    {
        var result = new
        {
            Transient1 = _transient1.GetId(),
            Transient2 = _transient2.GetId(),
            Scoped1 = _scoped1.GetId(),
            Scoped2 = _scoped2.GetId(),
            Singleton1 = _singleton1.GetId(),
            Singleton2 = _singleton2.GetId()
        };

        return Ok(result);
    }
}