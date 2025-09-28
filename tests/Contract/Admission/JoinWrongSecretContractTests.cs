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
            var payload = await create.Content.ReadFromJsonAsync<EventCreatedPayload>();
            _ = payload.Should().NotBeNull();
            var evtDetails = await Client.GetFromJsonAsync<EventDetails>($"/api/events/{payload!.EventId}");
            _ = evtDetails.Should().NotBeNull();
            var secret = evtDetails!.Secret;
            var arr = secret.Reverse().ToArray();
            var wrong = new string(arr);
            if (wrong == secret)
            {
                // ensure difference
                wrong = secret[..^1] + (secret[^1] == 'A' ? 'B' : 'A');
            }
            var response = await Client.PostAsJsonAsync($"/api/events/{payload.EventId}/join", new { secret = wrong });
            _ = response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
    internal sealed record EventDetails(string EventId, string Name, string Status, string Mode, string Secret, int JoinedCount);
    internal sealed record EventCreatedPayload(string EventId, string HostId, string Status, string Name);
}
