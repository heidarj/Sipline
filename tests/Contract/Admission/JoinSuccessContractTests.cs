// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Admission
{
    // T018: POST /api/events/{id}/join (correct secret bypass) -> 200 admitted
    public class JoinSuccessContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task PostJoinWithCorrectSecretShouldReturnOk()
        {
            var create = await Client.PostAsJsonAsync("/api/events", new { name = "Join Event" });
            _ = create.StatusCode.Should().Be(HttpStatusCode.Created);
            var payload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = payload.Should().NotBeNull();

            // Fetch actual secret
            var evtDetails = await Client.GetFromJsonAsync<EventDetails>($"/api/events/{payload!.EventId}");
            _ = evtDetails.Should().NotBeNull();
            var response = await Client.PostAsJsonAsync($"/api/events/{payload.EventId}/join", new { secret = evtDetails!.Secret });
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
