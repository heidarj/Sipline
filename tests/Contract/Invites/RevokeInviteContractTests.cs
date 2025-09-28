// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Invites
{
    // T021: DELETE /api/events/{id}/invites/{inviteId} -> 204
    public class RevokeInviteContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task DeleteInviteShouldReturnNoContent()
        {
            // Normally would create event & invite. Kept minimal for red state.
            var response = await Client.DeleteAsync("/api/events/dummy-id/invites/dummy-invite");
            _ = response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
