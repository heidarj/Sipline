// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Ratings
{
    // T012 contract: POST /api/events/{id}/ratings returns 201
    public class SubmitRatingContractTests : ContractTestBase
    {
        public SubmitRatingContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task PostRatingShouldReturnCreated()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Rate Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PostAsJsonAsync("/api/events/dummy-id/ratings", new { beerId = "b1", score = 4 });
            _ = response.StatusCode.Should().Be(HttpStatusCode.Created);
        }
    }
}
