using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events;

// T009: POST /api/events -> 201 with eventId, hostId, status=draft
public class CreateEventContractTests : ContractTestBase
{
    public CreateEventContractTests(WebAppFactory factory) : base(factory) { }

    [Fact]
    public async Task Post_events_should_return_201_and_minimal_contract() // Failing initially
    {
        var response = await Client.PostAsJsonAsync("/api/events", new { name = "Test Event" });

        response.StatusCode.Should().Be(HttpStatusCode.Created, "contract requires 201 on creation");

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        json.TryGetProperty("eventId", out _).Should().BeTrue();
        json.TryGetProperty("hostId", out _).Should().BeTrue();
        json.GetProperty("status").GetString().Should().Be("draft");
    }
}
