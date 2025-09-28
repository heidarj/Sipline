// Copyright (c) 2025 Sipline Contributors
using System.Threading.Tasks;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Hubs
{
    // T037 hub test: metrics.tick after change feed aggregation cycle
    public class MetricsTickHubTests(WebAppFactory factory) : ContractTestBase(factory)
    {
        [Fact]
        public async Task MetricsTickShouldBroadcast()
        {
            false.Should().BeTrue("metrics.tick hub event not implemented yet");
            await Task.CompletedTask;
        }
    }
}
