// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Admission
{
    // T019: POST /api/events/{id}/join wrong secret -> 400
    public class JoinWrongSecretContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostJoinWithWrongSecretShouldReturnBadRequest()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Join Event Wrong" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PostAsJsonAsync("/api/events/dummy-id/join", new { secret = "WRONG" });
            _ = response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
