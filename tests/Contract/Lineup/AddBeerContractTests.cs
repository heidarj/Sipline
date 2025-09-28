// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Lineup
{
    // T011 contract: POST /api/events/{id}/beers returns 201 lineup item
    public class AddBeerContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostBeerShouldReturnCreated()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Beer Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdPayload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = createdPayload.Should().NotBeNull();
            _ = createdPayload!.EventId.Should().NotBeNullOrWhiteSpace();

            var response = await Client.PostAsJsonAsync($"/api/events/{createdPayload.EventId}/beers", new { name = "Test Beer", externalId = "ext1" });
            _ = response.StatusCode.Should().Be(HttpStatusCode.Created, "adding a beer should return 201");
        }
    }
    internal sealed record EventCreatedPayload(string EventId, string HostId, string Status, string Name);
}
