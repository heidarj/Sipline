// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{
    // T014 contract: POST /api/events/{id}/close returns 200 and status closed
    public class CloseEventContractTests : ContractTestBase
    {
        public CloseEventContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task CloseEventShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Close Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PostAsync("/api/events/dummy-id/close", null);
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
