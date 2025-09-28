using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Ratings;

// T012: POST /api/events/{id}/ratings -> 201 rating doc, triggers hub rating.submitted (hub check later)
public class SubmitRatingContractTests : ContractTestBase
{
    public SubmitRatingContractTests(WebAppFactory factory) : base(factory) { }

    [Fact]
    public async Task Post_rating_should_return_201_and_include_id() // Failing initially
    {
        var create = await Client.PostAsJsonAsync("/api/events", new { name = "Rate Event" });
        create.StatusCode.Should().Be(HttpStatusCode.Created);
        // placeholder: event id not yet parseable (endpoint unimplemented) so we short-circuit expecting failure
        var response = await Client.PostAsJsonAsync("/api/events/placeholder/ratings", new { beerId = "b1", score = 4 });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
