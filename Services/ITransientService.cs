namespace DiLifetimesDemo.Services;

public interface ITransientService
{
    string GetId();
}

public class TransientService : ITransientService
{
    private readonly string _id;

    public TransientService()
    {
        _id = Guid.NewGuid().ToString();
    }

    public string GetId() => _id;
}