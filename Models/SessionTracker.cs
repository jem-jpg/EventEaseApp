namespace EventEaseApp.Services;

public class SessionTracker
{
    public Guid SessionId { get; } = Guid.NewGuid();

    public string? CurrentUserName { get; set; }
    public DateTime LastActivity { get; private set; } = DateTime.UtcNow;

    public void Touch()
    {
        LastActivity = DateTime.UtcNow;
    }
}
