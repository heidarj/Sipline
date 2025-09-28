// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Lineup
{
    // T028: DELETE /api/events/{id}/lineup/{lineupItemId} -> 204 (soft delete if rated)
    public class DeleteLineupItemContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task DeleteLineupItemShouldReturnNoContent()
        {
            var response = await Client.DeleteAsync("/api/events/dummy-id/lineup/dummy-lineup");
            _ = response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
