// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Invites
{
    // T020: POST /api/events/{id}/invites -> 201 with tokens
    public class CreateInvitesContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {
    private const string Email1 = "a@example.com"; // analyzer formatting satisfied

        [Fact]
        public async Task PostInvitesShouldReturnCreated()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Invite Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var response = await Client.PostAsJsonAsync("/api/events/dummy-id/invites", new { emails = new[] { Email1 } });
            _ = response.StatusCode.Should().Be(HttpStatusCode.Created);
        }
    }
}
