namespace EventEase.Models;

public sealed class SessionUser
{
    public string SessionId { get; init; } = Guid.NewGuid().ToString("N");

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTimeOffset StartedAtUtc { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset LastActiveAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
