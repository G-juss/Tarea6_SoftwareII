using Microsoft.Extensions.DependencyInjection;

namespace DiLifetimesDemo.Services;

public interface ISafeSingletonService
{
    string GetScopedId();
}

public class SafeSingletonService : ISafeSingletonService
{
    private readonly IServiceProvider _serviceProvider;

    public SafeSingletonService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public string GetScopedId()
    {
        using var scope = _serviceProvider.CreateScope();
        var scopedService = scope.ServiceProvider.GetRequiredService<IScopedService>();
        return scopedService.GetId();
    }
}