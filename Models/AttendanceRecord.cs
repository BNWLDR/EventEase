namespace EventEase.Models;

public sealed class AttendanceRecord
{
    public Guid RegistrationId { get; init; } = Guid.NewGuid();

    public int EventId { get; init; }

    public string EventName { get; init; } = string.Empty;

    public string RegistrantName { get; init; } = string.Empty;

    public string RegistrantEmail { get; init; } = string.Empty;

    public int PartySize { get; init; }

    public DateTimeOffset RegisteredAtUtc { get; init; } = DateTimeOffset.UtcNow;

    public bool Attended { get; set; }
}
