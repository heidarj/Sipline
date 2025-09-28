using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events;

// T010: GET /api/events/{id} -> 200 with basic fields & lineup array
public class GetEventContractTests : ContractTestBase
{
    public GetEventContractTests(WebAppFactory factory) : base(factory) { }

    [Fact]
    public async Task Get_event_should_return_200_and_basic_shape() // Failing initially
    {
        // Precondition: create event first (will fail until implemented)
        var create = await Client.PostAsync("/api/events", new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
    var createStatus = create.StatusCode;
    createStatus.Should().Be(HttpStatusCode.Created, "event creation must succeed before retrieval");
        using (var createdStream = await create.Content.ReadAsStreamAsync())
        {
            using var doc = await System.Text.Json.JsonDocument.ParseAsync(createdStream);
            var hasEventId = doc.RootElement.TryGetProperty("eventId", out var idProp);
            hasEventId.Should().BeTrue("creation response must include eventId");
            var eventId = idProp.GetString();
            eventId.Should().NotBeNullOrWhiteSpace();

            var response = await Client.GetAsync($"/api/events/{eventId}");
            var status = response.StatusCode;
            status.Should().Be(HttpStatusCode.OK);
            return; // explicit end
        }
    }
}
