using Haly.WebApp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Haly.IntegrationTests.Fixtures;

// Use this fixture for tests that don't need a database.
public class HalyApiWithoutDbFactory : WebApplicationFactory<IApiMarker>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Disable sentry integration for tests.
        builder.UseSentry(options => { options.Dsn = ""; });
    }
}
