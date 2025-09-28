// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Ratings
{
    // T012 contract: POST /api/events/{id}/ratings returns 201
    public class SubmitRatingContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostRatingShouldReturnCreated()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Rate Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdEvent = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = createdEvent.Should().NotBeNull();
            _ = createdEvent!.EventId.Should().NotBeNullOrWhiteSpace();

            // Add a beer to rate
            var addBeer = await Client.PostAsJsonAsync($"/api/events/{createdEvent.EventId}/beers", new { name = "Rated Beer", externalId = "rb1" });
            _ = addBeer.StatusCode.Should().Be(HttpStatusCode.Created);
            var beerPayload = await addBeer.Content.ReadFromJsonAsync<BeerCreatedPayload>();
            _ = beerPayload.Should().NotBeNull();
            _ = beerPayload!.BeerId.Should().NotBeNullOrWhiteSpace();

            var response = await Client.PostAsJsonAsync($"/api/events/{createdEvent.EventId}/ratings", new { beerId = beerPayload.BeerId, score = 4 });
            _ = response.StatusCode.Should().Be(HttpStatusCode.Created);
        }
    }

    internal sealed record EventCreatedPayload(string EventId, string HostId, string Status, string Name);
    internal sealed record BeerCreatedPayload(string BeerId, string Name, string? ExternalId);
}
