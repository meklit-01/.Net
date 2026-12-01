namespace AddisEats.Api.Services;

public class SystemClock : IClock
{
    public DateTime GetCurrentTime()
    {
        return DateTime.UtcNow;
    }
}