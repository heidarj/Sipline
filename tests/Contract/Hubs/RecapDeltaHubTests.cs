// Copyright (c) 2025 Sipline Contributors
using System.Threading.Tasks;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Hubs
{
    // T036 hub test: recap.delta streaming progression pre-close
    public class RecapDeltaHubTests(WebAppFactory factory) : ContractTestBase(factory)
    {
        [Fact]
        public async Task RecapDeltaShouldStream()
        {
            false.Should().BeTrue("recap.delta hub streaming not implemented yet");
            await Task.CompletedTask;
        }
    }
}
