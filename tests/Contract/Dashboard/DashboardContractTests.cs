// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Dashboard
{
    // T022: GET /api/dashboard -> 200 upcoming/past lists
    public class DashboardContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetDashboardShouldReturnOk()
        {
            var response = await Client.GetAsync("/api/dashboard");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
