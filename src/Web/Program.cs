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

// T086: GET /api/events/{eventId}
app.MapGet("/api/events/{eventId}", (string eventId) =>
{
    return InMemoryEvents.TryGet(eventId, out var evt)
        ? Results.Ok(new { eventId = evt.Id, evt.Name, evt.Status })
        : Results.NotFound();
});

// T087: POST /api/events/{eventId}/beers (minimal: store beer list on event record)
app.MapPost("/api/events/{eventId}/beers", (string eventId, AddBeerRequest req) =>
{
    if (!InMemoryEvents.TryGet(eventId, out _))
    {
        return Results.NotFound();
    }
    var beer = InMemoryEvents.AddBeer(eventId, req.Name ?? "Unnamed Beer", req.ExternalId);
    return Results.Created($"/api/events/{eventId}/beers/{beer.BeerId}", new { beerId = beer.BeerId, beer.Name, beer.ExternalId });
});

app.MapPost("/api/events/{eventId}/ratings", (string eventId) => Results.StatusCode(StatusCodes.Status501NotImplemented));

app.Run();

// Supporting temporary types placed after top-level statements (allowed)
internal static class InMemoryEvents
{
    private static readonly Dictionary<string, EventRecord> Events = [];

    public static EventRecord Add(string name, string hostId)
    {
        var id = Guid.NewGuid().ToString("n");
        var evt = new EventRecord(id, name, "draft", DateTimeOffset.UtcNow, hostId, []);
        Events[id] = evt;
        return evt;
    }

    public static bool TryGet(string id, out EventRecord evt) => Events.TryGetValue(id, out evt!);

    public static BeerRecord AddBeer(string eventId, string name, string? externalId)
    {
        var beer = new BeerRecord(Guid.NewGuid().ToString("n"), name, externalId);
        if (Events.TryGetValue(eventId, out var evt))
        {
            if (!string.IsNullOrWhiteSpace(externalId) && evt.Beers.Any(b => b.ExternalId == externalId))
            {
                // Duplicate prevention (minimal) — future: return 409
            }
            evt.Beers.Add(beer);
        }
        return beer;
    }
}

internal sealed record EventRecord(string Id, string Name, string Status, DateTimeOffset CreatedAt, string HostId, List<BeerRecord> Beers);
internal sealed record BeerRecord(string BeerId, string Name, string? ExternalId);
internal sealed record CreateEventRequest(string? Name);
internal sealed record AddBeerRequest(string? Name, string? ExternalId);
