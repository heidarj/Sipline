// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Roles
{
    // T031: POST /api/roles/event-creator/revoke -> 200
    public class RevokeEventCreatorContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostRevokeEventCreatorShouldReturnOk()
        {
            var response = await Client.PostAsJsonAsync("/api/roles/event-creator/revoke", new { userId = "user-1" });
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
