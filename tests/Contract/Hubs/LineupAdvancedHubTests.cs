// Copyright (c) 2025 Sipline Contributors
using System.Threading.Tasks;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Hubs
{
    // T035 hub test: lineup.advanced broadcast after activation endpoint
    public class LineupAdvancedHubTests(WebAppFactory factory) : ContractTestBase(factory)
    {
        [Fact]
        public async Task LineupAdvancedShouldBroadcast()
        {
            false.Should().BeTrue("lineup advance hub event not implemented yet");
            await Task.CompletedTask;
        }
    }
}
