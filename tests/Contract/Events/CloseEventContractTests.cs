// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T014 contract: POST /api/events/{id}/close returns 200 and status closed
    public class CloseEventContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task CloseEventShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Close Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var payload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = payload.Should().NotBeNull();
            var response = await Client.PostAsync($"/api/events/{payload!.EventId}/close", null);
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
