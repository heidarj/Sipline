// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T010 contract: GET /api/events/{id} should return 200 with basic fields & lineup array
    public class GetEventContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetEventShouldReturnOk()
        {
            // Pre-create event
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdPayload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = createdPayload.Should().NotBeNull();
            _ = createdPayload!.EventId.Should().NotBeNullOrWhiteSpace();

            var response = await Client.GetAsync($"/api/events/{createdPayload.EventId}");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK, "GET should return 200 for existing event");
        }
    }
    internal sealed record EventCreatedPayload(string EventId, string HostId, string Status, string Name);
}
