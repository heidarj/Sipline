// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace Contract.Lineup
{
    // T028: DELETE /api/events/{id}/lineup/{lineupItemId} -> 204 (soft delete if rated)
    public class DeleteLineupItemContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task DeleteLineupItemShouldReturnNoContent()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Lineup Delete" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var evt = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = evt.Should().NotBeNull();

            var addBeer = await Client.PostAsJsonAsync($"/api/events/{evt!.EventId}/beers", new { name = "Delete Me", externalId = "del1" });
            _ = addBeer.StatusCode.Should().Be(HttpStatusCode.Created);
            var beer = await addBeer.Content.ReadFromJsonAsync<BeerCreatedPayload>();
            _ = beer.Should().NotBeNull();

            var response = await Client.DeleteAsync($"/api/events/{evt.EventId}/lineup/{beer!.BeerId}");
            _ = response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
    internal sealed record BeerCreatedPayload(string BeerId, string Name, string? ExternalId);
}
