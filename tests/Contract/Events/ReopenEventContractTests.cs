// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T015 contract: POST /api/events/{id}/reopen returns 200 status active
    public class ReopenEventContractTests : ContractTestBase
    {
        public ReopenEventContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task ReopenEventShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Reopen Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PostAsync("/api/events/dummy-id/reopen", null);
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
