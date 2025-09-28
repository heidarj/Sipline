// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T010 contract: GET /api/events/{id} should return 200 with basic fields & lineup array
    public class GetEventContractTests : ContractTestBase
    {
        public GetEventContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task GetEventShouldReturnOk()
        {
            // Pre-create event
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            // Placeholder eventId extraction once implemented; for now force failure by expecting 200 from placeholder 501 endpoint
            var response = await Client.GetAsync($"/api/events/dummy-id");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
