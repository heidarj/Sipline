// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Ratings
{
    // T013 contract: PUT /api/events/{id}/ratings/{ratingId} returns 200 with revision increment
    public class EditRatingContractTests : ContractTestBase
    {
        public EditRatingContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task PutRatingShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Rate Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PutAsync("/api/events/dummy-id/ratings/dummy-rating", new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
