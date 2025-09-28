// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Ratings
{
    // T013 contract: PUT /api/events/{id}/ratings/{ratingId} returns 200 with revision increment
    public class EditRatingContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PutRatingShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Rate Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var evtPayload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = evtPayload.Should().NotBeNull();

            var addBeer = await Client.PostAsJsonAsync($"/api/events/{evtPayload!.EventId}/beers", new { name = "Rated Beer", externalId = "edit-b1" });
            _ = addBeer.StatusCode.Should().Be(HttpStatusCode.Created);
            var beerPayload = await addBeer.Content.ReadFromJsonAsync<BeerCreatedPayload>();
            _ = beerPayload.Should().NotBeNull();

            var submit = await Client.PostAsJsonAsync($"/api/events/{evtPayload.EventId}/ratings", new { beerId = beerPayload!.BeerId, score = 3 });
            _ = submit.StatusCode.Should().Be(HttpStatusCode.Created);
            var ratingPayload = await submit.Content.ReadFromJsonAsync<RatingCreatedPayload>();
            _ = ratingPayload.Should().NotBeNull();

            var update = await Client.PutAsJsonAsync($"/api/events/{evtPayload.EventId}/ratings/{ratingPayload!.RatingId}", new { score = 5 });
            _ = update.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }

    // Reuse payload shapes defined in other contract test files; duplicate type declarations removed.
    internal sealed record RatingCreatedPayload(string RatingId, string BeerId, int Score);
}
