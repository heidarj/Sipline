// Copyright (c) 2025 Sipline Contributors
using System.Threading.Tasks;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Hubs
{
    // T034 hub test: rating.updated broadcast after PUT rating
    public class RatingUpdatedHubTests(WebAppFactory factory) : ContractTestBase(factory)
    {
        [Fact]
        public async Task RatingUpdatedShouldBroadcast()
        {
            false.Should().BeTrue("hub broadcast not implemented yet");
            await Task.CompletedTask;
        }
    }
}
