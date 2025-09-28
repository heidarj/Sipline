// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace Contract.Metrics
{
    // T025: GET /api/events/{id}/metrics host/admin -> 200
    public class EventMetricsContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetEventMetricsShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Metrics Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var payload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = payload.Should().NotBeNull();
            var response = await Client.GetAsync($"/api/events/{payload!.EventId}/metrics");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
    internal sealed record EventCreatedPayload(string EventId, string HostId, string Status, string Name);
}
