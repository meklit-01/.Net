namespace AddisEats.Api.Services;

public class SystemClock : IClock
{
    private readonly DateTime _createdAt;

    public SystemClock()
    {
        _createdAt = DateTime.UtcNow;
    }
    public DateTime GetCurrentTime()
    {
        return _createdAt;
    }
}