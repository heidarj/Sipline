// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T016 contract: GET /api/events/{id}/recap returns 200 immutable after close
    public class RecapContractTests : ContractTestBase
    {
        public RecapContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task GetRecapShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Recap Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.GetAsync("/api/events/dummy-id/recap");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
