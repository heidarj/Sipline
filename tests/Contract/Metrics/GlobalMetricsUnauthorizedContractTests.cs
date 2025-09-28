// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Metrics
{
    // T024: GET /api/admin/metrics/global non-admin -> 403
    public class GlobalMetricsUnauthorizedContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetGlobalMetricsShouldReturnForbidden()
        {
            var response = await Client.GetAsync("/api/admin/metrics/global");
            _ = response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}
