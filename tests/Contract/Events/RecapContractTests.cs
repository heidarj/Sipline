// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T016 contract: GET /api/events/{id}/recap returns 200 immutable after close
    public class RecapContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetRecapShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Recap Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var payload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = payload.Should().NotBeNull();
            // Close to simulate recap eligibility
            var close = await Client.PostAsync($"/api/events/{payload!.EventId}/close", null);
            _ = close.StatusCode.Should().Be(HttpStatusCode.OK);
            var response = await Client.GetAsync($"/api/events/{payload.EventId}/recap");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
