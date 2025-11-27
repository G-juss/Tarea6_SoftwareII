namespace DiLifetimesDemo.Services;

public interface IScopedService
{
    string GetId();
}

public class ScopedService : IScopedService
{
    private readonly string _id;

    public ScopedService()
    {
        _id = Guid.NewGuid().ToString();
    }

    public string GetId() => _id;
}