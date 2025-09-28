// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Security
{
    // T026: POST /api/events/{id}/secret/regenerate -> 200
    public class RegenerateSecretContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostRegenerateSecretShouldReturnOk()
        {
            var response = await Client.PostAsync("/api/events/dummy-id/secret/regenerate", new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
