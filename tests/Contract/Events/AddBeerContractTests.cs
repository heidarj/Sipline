// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T011 contract: POST /api/events/{id}/beers (manual add) -> 201 lineup item, prevents duplicate external_id
    public class AddBeerContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {
        [Fact]
        public async Task PostBeerShouldReturnCreated()
        {
            // Arrange create event first
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Event" });
            var created = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = created.Should().NotBeNull();

            // Act
            var response = await Client.PostAsJsonAsync($"/api/events/{created!.EventId}/beers", new { name = "Sample Beer", external_id = (string?)null });

            // Assert (expected failing until implemented)
            _ = response.StatusCode.Should().Be(HttpStatusCode.Created, "should create lineup item");
        }
    }

    internal sealed record EventCreatedPayload(string EventId, string HostId, string Status, string Name);
}
