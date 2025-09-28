// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using System.Net.Http.Json;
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
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Secret Regen" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = created.Should().NotBeNull();
            var response = await Client.PostAsync($"/api/events/{created!.EventId}/secret/regenerate", new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
    internal sealed record EventCreatedPayload(string EventId, string HostId, string Status, string Name);
}
