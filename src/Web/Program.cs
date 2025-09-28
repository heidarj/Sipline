// Copyright (c) 2025 Sipline Contributors
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Placeholder endpoints to allow contract tests to compile; they intentionally return 501
app.MapPost("/api/events", () => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapGet("/api/events/{eventId}", (string eventId) => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapPost("/api/events/{eventId}/beers", (string eventId) => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapPost("/api/events/{eventId}/ratings", (string eventId) => Results.StatusCode(StatusCodes.Status501NotImplemented));

app.Run();
