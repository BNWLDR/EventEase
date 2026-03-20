using EventEase.Data;
using EventEase.Models;

namespace EventEase.State;

public sealed class SessionStateService
{
    private readonly List<AttendanceRecord> records = [];

    public SessionUser? CurrentUser { get; private set; }

    public IReadOnlyList<AttendanceRecord> AttendanceRecords => records;

    public int TotalRegistrations => records.Count;

    public int TotalAttendees => records.Where(record => record.Attended).Sum(record => record.PartySize);

    public bool RegisterForEvent(EventSummary eventSummary, RegistrationFormModel formModel)
    {
        EnsureSession(formModel.FullName, formModel.Email);

        var duplicate = records.Any(record =>
            record.EventId == eventSummary.Id
            && string.Equals(record.RegistrantEmail, formModel.Email, StringComparison.OrdinalIgnoreCase));

        if (duplicate)
        {
            return false;
        }

        records.Add(new AttendanceRecord
        {
            EventId = eventSummary.Id,
            EventName = eventSummary.Name,
            RegistrantName = formModel.FullName.Trim(),
            RegistrantEmail = formModel.Email.Trim(),
            PartySize = formModel.PartySize,
            Attended = false
        });

        return true;
    }

    public void SetAttendance(Guid registrationId, bool attended)
    {
        var record = records.FirstOrDefault(item => item.RegistrationId == registrationId);
        if (record is null)
        {
            return;
        }

        record.Attended = attended;
        TouchSession();
    }

    private void EnsureSession(string fullName, string email)
    {
        if (CurrentUser is null || !string.Equals(CurrentUser.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            CurrentUser = new SessionUser
            {
                FullName = fullName.Trim(),
                Email = email.Trim()
            };
            return;
        }

        CurrentUser.FullName = fullName.Trim();
        TouchSession();
    }

    private void TouchSession()
    {
        if (CurrentUser is null)
        {
            return;
        }

        CurrentUser.LastActiveAtUtc = DateTimeOffset.UtcNow;
    }
}
