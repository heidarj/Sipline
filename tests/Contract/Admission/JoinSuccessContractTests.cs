// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Admission
{
    // T018: POST /api/events/{id}/join (correct secret bypass) -> 200 admitted
    public class JoinSuccessContractTests : ContractTestBase
    {
        public JoinSuccessContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task PostJoinWithCorrectSecretShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Join Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PostAsJsonAsync("/api/events/dummy-id/join", new { secret = "RIGHT" });
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
