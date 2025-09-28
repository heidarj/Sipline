// Copyright (c) 2025 Sipline Contributors
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// T085 minimal implementation: in-memory event creation (temporary)
app.MapPost("/api/events", (CreateEventRequest req) =>
{
	var name = string.IsNullOrWhiteSpace(req.Name) ? "Untitled Event" : req.Name.Trim();
	var evt = InMemoryEvents.Add(name, hostId: "host-unknown");
	return Results.Created($"/api/events/{evt.Id}", new { eventId = evt.Id, hostId = evt.HostId, status = evt.Status, name = evt.Name });
});

// Still placeholders for future tasks
app.MapGet("/api/events/{eventId}", (string eventId) => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapPost("/api/events/{eventId}/beers", (string eventId) => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapPost("/api/events/{eventId}/ratings", (string eventId) => Results.StatusCode(StatusCodes.Status501NotImplemented));

app.Run();

// Supporting temporary types placed after top-level statements (allowed)
internal static class InMemoryEvents
{
	private static readonly Dictionary<string, EventRecord> Events = new();

	public static EventRecord Add(string name, string hostId)
	{
		var id = Guid.NewGuid().ToString("n");
		var evt = new EventRecord(id, name, "draft", DateTimeOffset.UtcNow, hostId);
		Events[id] = evt;
		return evt;
	}

	public static bool TryGet(string id, out EventRecord evt) => Events.TryGetValue(id, out evt!);
}

internal sealed record EventRecord(string Id, string Name, string Status, DateTimeOffset CreatedAt, string HostId);
internal sealed record CreateEventRequest(string? Name);
