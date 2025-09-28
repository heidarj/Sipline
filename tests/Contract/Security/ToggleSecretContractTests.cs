// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Security
{
    // T027: POST /api/events/{id}/secret/toggle -> 200
    public class ToggleSecretContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostToggleSecretShouldReturnOk()
        {
            var response = await Client.PostAsJsonAsync("/api/events/dummy-id/secret/toggle", new { enabled = true, bypassApproval = true });
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
