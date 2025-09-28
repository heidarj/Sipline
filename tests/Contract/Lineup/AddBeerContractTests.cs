// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Lineup
{
    // T011 contract: POST /api/events/{id}/beers returns 201 lineup item
    public class AddBeerContractTests : ContractTestBase
    {
        public AddBeerContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task PostBeerShouldReturnCreated()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Beer Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PostAsJsonAsync("/api/events/dummy-id/beers", new { name = "Test Beer", externalId = "ext1" });
            _ = response.StatusCode.Should().Be(HttpStatusCode.Created);
        }
    }
}
