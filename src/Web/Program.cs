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
        ? Results.Ok(new { eventId = evt.Id, evt.Name, evt.Status, evt.Mode, evt.Secret, evt.JoinedCount })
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

// T088 (early slice to satisfy T012): POST /api/events/{eventId}/ratings
app.MapPost("/api/events/{eventId}/ratings", (string eventId, SubmitRatingRequest req) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    if (req is null || string.IsNullOrWhiteSpace(req.BeerId))
    {
        return Results.BadRequest();
    }
    var rating = InMemoryEvents.AddOrUpdateRating(eventId, req.BeerId, req.Score);
    return Results.Created($"/api/events/{eventId}/ratings/{rating.RatingId}", new { ratingId = rating.RatingId, rating.BeerId, rating.Score });
});

// T089 early: PUT /api/events/{eventId}/ratings/{ratingId}
app.MapPut("/api/events/{eventId}/ratings/{ratingId}", (string eventId, string ratingId, UpdateRatingRequest req) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    var rating = evt.Ratings.FirstOrDefault(r => r.RatingId == ratingId);
    if (rating is null)
    {
        return Results.NotFound();
    }
    rating.Score = req.Score;
    return Results.Ok(new { ratingId = rating.RatingId, rating.BeerId, rating.Score });
});

// T090 minimal: POST /api/events/{eventId}/close
app.MapPost("/api/events/{eventId}/close", (string eventId) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    if (evt.Status == "closed")
    {
        return Results.Ok(new { eventId = evt.Id, status = evt.Status });
    }
    evt.Status = "closed"; // minimal state change
    return Results.Ok(new { eventId = evt.Id, status = evt.Status });
});

// T091 minimal: POST /api/events/{eventId}/reopen
app.MapPost("/api/events/{eventId}/reopen", (string eventId) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    if (evt.Status != "closed")
    {
        return Results.Ok(new { eventId = evt.Id, status = evt.Status });
    }
    evt.Status = "draft"; // revert to draft for simplicity
    return Results.Ok(new { eventId = evt.Id, status = evt.Status });
});

// T092 minimal: GET /api/events/{eventId}/recap
app.MapGet("/api/events/{eventId}/recap", (string eventId) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    // Allow recap even if not closed yet (will tighten later) but include counts
    var totalBeers = evt.Beers.Count;
    var avgScore = evt.Ratings.Count == 0 ? 0 : evt.Ratings.Average(r => r.Score);
    return Results.Ok(new { eventId = evt.Id, status = evt.Status, beers = totalBeers, averageScore = avgScore });
});

// T093 minimal: DELETE /api/events/{eventId}/lineup/{beerId}
app.MapDelete("/api/events/{eventId}/lineup/{beerId}", (string eventId, string beerId) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    var beer = evt.Beers.FirstOrDefault(b => b.BeerId == beerId);
    if (beer is null)
    {
        // Idempotent delete semantics
        return Results.NoContent();
    }
    _ = evt.Beers.Remove(beer);
    return Results.NoContent();
});

// T094 minimal: GET /api/dashboard (returns all events split by closed vs draft)
app.MapGet("/api/dashboard", () =>
{
    var all = InMemoryEvents.All();
    var upcoming = all.Where(e => e.Status != "closed").Select(e => new { e.Id, e.Name, e.Status });
    var past = all.Where(e => e.Status == "closed").Select(e => new { e.Id, e.Name, e.Status });
    return Results.Ok(new { upcoming, past });
});

// T095 minimal: GET /api/discovery/public-events (treat all draft events as public for now)
app.MapGet("/api/discovery/public-events", () =>
{
    var publicEvents = InMemoryEvents.All().Where(e => e.Status != "closed").Select(e => new { e.Id, e.Name });
    return Results.Ok(new { events = publicEvents });
});

// T096 minimal: GET /api/admin/metrics/global (no auth -> 403 placeholder)
app.MapGet("/api/admin/metrics/global", () => Results.StatusCode(StatusCodes.Status403Forbidden));

// T097 minimal: GET /api/events/{eventId}/metrics (returns counts)
app.MapGet("/api/events/{eventId}/metrics", (string eventId) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    var ratings = evt.Ratings.Count;
    var beers = evt.Beers.Count;
    var avg = ratings == 0 ? 0 : evt.Ratings.Average(r => r.Score);
    return Results.Ok(new { eventId = evt.Id, beers, ratings, averageScore = avg });
});

// T098 minimal: POST /api/events/{eventId}/mode { mode }
app.MapPost("/api/events/{eventId}/mode", (string eventId, ChangeModeRequest req) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    if (string.IsNullOrWhiteSpace(req.Mode))
    {
        return Results.BadRequest();
    }
    evt.Mode = req.Mode;
    return Results.Ok(new { eventId = evt.Id, evt.Mode });
});

// T099 + T100 minimal: POST /api/events/{eventId}/join { secret }
app.MapPost("/api/events/{eventId}/join", (string eventId, JoinRequest req) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    var provided = req.Secret ?? string.Empty;
    if (string.Equals(provided, evt.Secret, StringComparison.Ordinal))
    {
        evt.JoinedCount++;
        return Results.Ok(new { eventId = evt.Id, admitted = true });
    }
    evt.FailedJoinAttempts++;
    return Results.BadRequest();
});

// T101: POST /api/events/{eventId}/secret/regenerate
app.MapPost("/api/events/{eventId}/secret/regenerate", (string eventId) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    var old = evt.Secret;
    evt.Secret = Guid.NewGuid().ToString("n")[..6].ToUpperInvariant();
    return Results.Ok(new { eventId = evt.Id, previous = old, current = evt.Secret });
});

// T102: POST /api/events/{eventId}/secret/toggle { enabled, bypassApproval }
app.MapPost("/api/events/{eventId}/secret/toggle", (string eventId, ToggleSecretRequest req) =>
{
    if (!InMemoryEvents.TryGet(eventId, out var evt))
    {
        return Results.NotFound();
    }
    evt.SecretEnabled = req.Enabled;
    evt.SecretBypassApproval = req.BypassApproval;
    return Results.Ok(new { eventId = evt.Id, evt.SecretEnabled, evt.SecretBypassApproval });
});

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
    public static IEnumerable<EventRecord> All() => Events.Values;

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

    public static RatingRecord AddOrUpdateRating(string eventId, string beerId, int score)
    {
        if (!Events.TryGetValue(eventId, out var evt))
        {
            throw new InvalidOperationException("Event not found");
        }
        var existing = evt.Ratings.FirstOrDefault(r => r.BeerId == beerId);
        if (existing is not null)
        {
            existing.Score = score; // minimal update semantics
            return existing;
        }
        var rating = new RatingRecord(Guid.NewGuid().ToString("n"), beerId, score);
        evt.Ratings.Add(rating);
        return rating;
    }
}

internal sealed record EventRecord(string Id, string Name, string Status, DateTimeOffset CreatedAt, string HostId, List<BeerRecord> Beers)
{
    public List<RatingRecord> Ratings { get; } = [];
    public string Status { get; set; } = Status; // make status mutable for close/reopen
    public string Mode { get; set; } = "structured"; // default mode
    public string Secret { get; set; } = Guid.NewGuid().ToString("n")[..6].ToUpperInvariant();
    public int JoinedCount { get; set; }
    public int FailedJoinAttempts { get; set; }
    public bool SecretEnabled { get; set; } = true;
    public bool SecretBypassApproval { get; set; }
}
internal sealed record BeerRecord(string BeerId, string Name, string? ExternalId);
internal sealed record CreateEventRequest(string? Name);
internal sealed record AddBeerRequest(string? Name, string? ExternalId);
internal sealed record SubmitRatingRequest(string BeerId, int Score);
internal sealed record UpdateRatingRequest(int Score);
internal sealed record ChangeModeRequest(string Mode);
internal sealed record JoinRequest(string? Secret);
internal sealed record ToggleSecretRequest(bool Enabled, bool BypassApproval);
internal sealed class RatingRecord(string RatingId, string BeerId, int Score)
{
    public string RatingId { get; } = RatingId;
    public string BeerId { get; } = BeerId;
    public int Score { get; set; } = Score;
}
