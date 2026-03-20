namespace EventEase.Data;

public sealed record EventSummary(int Id, string Name, DateOnly Date, string Location, string Description);

public static class EventCatalog
{
    public static IReadOnlyList<EventSummary> All { get; } =
    [
        new EventSummary(1, "City Tech Conference", new DateOnly(2026, 4, 12), "Seattle, WA", "A one-day conference focused on modern web engineering, AI tooling, and developer productivity."),
        new EventSummary(2, "Spring Music Fest", new DateOnly(2026, 5, 3), "Austin, TX", "An outdoor music festival featuring indie bands, food vendors, and evening headline performances."),
        new EventSummary(3, "Startup Networking Night", new DateOnly(2026, 5, 20), "New York, NY", "Connect with founders, investors, and product leaders in an evening of talks and guided networking."),
        new EventSummary(4, "Design & UX Summit", new DateOnly(2026, 6, 8), "San Francisco, CA", "Workshops and panels covering product design systems, accessibility, and customer experience strategy.")
    ];

    private static readonly IReadOnlyDictionary<int, EventSummary> ById = All.ToDictionary(evt => evt.Id);

    public static EventSummary? FindById(int id)
    {
        return ById.GetValueOrDefault(id);
    }
}
