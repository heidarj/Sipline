// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Discovery
{
    // T023: GET /api/discovery/public-events -> 200 list
    public class PublicDiscoveryContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetPublicEventsShouldReturnOk()
        {
            var response = await Client.GetAsync("/api/discovery/public-events");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
