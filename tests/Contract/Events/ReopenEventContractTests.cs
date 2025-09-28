// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T015 contract: POST /api/events/{id}/reopen returns 200 status active
    public class ReopenEventContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task ReopenEventShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Reopen Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var payload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = payload.Should().NotBeNull();
            // Close first to allow reopen later
            var close = await Client.PostAsync($"/api/events/{payload!.EventId}/close", null);
            _ = close.StatusCode.Should().Be(HttpStatusCode.OK);
            var response = await Client.PostAsync($"/api/events/{payload.EventId}/reopen", null);
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
