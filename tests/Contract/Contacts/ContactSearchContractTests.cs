// Copyright (c) 2025 Sipline Contributors
using System.Net;
using Contract.Infrastructure;
using FluentAssertions;
using Xunit;

namespace Contract.Contacts
{
    // T029: GET /api/contacts/search?q= -> 200 results ≤10
    public class ContactSearchContractTests(WebAppFactory factory) : ContractTestBase(factory)
    {

        [Fact]
        public async Task GetContactSearchShouldReturnOk()
        {
            var response = await Client.GetAsync("/api/contacts/search?q=alice");
            _ = response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
