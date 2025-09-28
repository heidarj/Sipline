// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Highlight
{
    // T032: GET /api/events/{id}/highlight -> 200 current dynamic highlights
    public class HighlightContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetHighlightShouldReturnOk()
        {
            var response = await Client.GetAsync("/api/events/dummy-id/highlight");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
