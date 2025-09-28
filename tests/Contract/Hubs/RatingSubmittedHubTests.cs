// Copyright (c) 2025 Sipline Contributors
using System.Threading.Tasks;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Hubs
{
    // T033 hub test: rating.submitted broadcast after POST rating
    public class RatingSubmittedHubTests(WebAppFactory factory) : ContractTestBase(factory)
    {
        [Fact]
        public async Task RatingSubmittedShouldBroadcast()
        {
            // TODO: connect SignalR client, create event, submit rating, assert message received
            // Failing placeholder assertion
            false.Should().BeTrue("hub broadcast not implemented yet");
            await Task.CompletedTask;
        }
    }
}
