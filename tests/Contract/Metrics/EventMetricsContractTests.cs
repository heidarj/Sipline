// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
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
            var response = await Client.GetAsync("/api/events/dummy-id/metrics");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
