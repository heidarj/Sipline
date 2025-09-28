// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Roles
{
    // T030: POST /api/roles/event-creator/grant -> 200
    public class GrantEventCreatorContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostGrantEventCreatorShouldReturnOk()
        {
            var response = await Client.PostAsJsonAsync("/api/roles/event-creator/grant", new { userId = "user-1" });
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
