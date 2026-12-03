namespace PagerDutySample.Services;

public class HealthService
{
    public object GetStatus() => new
    {
        Status = "Healthy",
        Machine = Environment.MachineName,
        TimestampUtc = DateTime.UtcNow
    };
}
