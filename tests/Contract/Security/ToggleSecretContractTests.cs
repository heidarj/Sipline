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
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Secret Toggle" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = created.Should().NotBeNull();
            var response = await Client.PostAsJsonAsync($"/api/events/{created!.EventId}/secret/toggle", new { enabled = true, bypassApproval = true });
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
