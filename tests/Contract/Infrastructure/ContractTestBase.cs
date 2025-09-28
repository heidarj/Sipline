using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Contract.Infrastructure;

public abstract class ContractTestBase : IClassFixture<WebAppFactory>
{
    protected readonly HttpClient Client;

    protected ContractTestBase(WebAppFactory factory)
    {
        Client = factory.CreateClient();
    }
}

public class WebAppFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Customize DI for tests later (in-memory stores, fakes, etc.)
        return base.CreateHost(builder);
    }
}
