// Copyright (c) 2025 Sipline Contributors
using System.Net;
using System.Net.Http.Json;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Events
{

// T009 contract: POST /api/events should return 201 with eventId, hostId, status=draft
    public class CreateEventContractTests : ContractTestBase
    {
        public CreateEventContractTests(WebAppFactory factory) : base(factory) { }

        [Fact]
        public async Task PostEventsShouldReturnCreated() // Failing initially
        {
            var response = await Client.PostAsJsonAsync("/api/events", new { name = "Test Event" });
            var status = response.StatusCode; // ensure value used
            _ = status.Should().Be(HttpStatusCode.Created, "endpoint must return 201 (currently placeholder 501 expected to fail)");
        }
    }
}
