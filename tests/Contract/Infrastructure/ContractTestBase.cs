// Copyright (c) 2025 Sipline Contributors
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Contract.Infrastructure
{
    public abstract class ContractTestBase(WebAppFactory factory) : IClassFixture<WebAppFactory>
    {
        protected HttpClient Client { get; } = factory.CreateClient();
    }

    public class WebAppFactory : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Customize DI for tests later (in-memory stores, fakes, etc.)
            return base.CreateHost(builder);
        }
    }
}
