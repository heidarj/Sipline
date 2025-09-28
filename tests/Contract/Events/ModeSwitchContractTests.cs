// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T017: POST /api/events/{id}/mode -> 200 & hub mode.switched (later)
    public class ModeSwitchContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostModeShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Mode Switch Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var payload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = payload.Should().NotBeNull();
            var response = await Client.PostAsJsonAsync($"/api/events/{payload!.EventId}/mode", new { mode = "free" });
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
