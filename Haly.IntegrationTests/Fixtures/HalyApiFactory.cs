using System.Data.Common;
using Haly.WebApp;
using Haly.WebApp.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Respawn;
using Testcontainers.PostgreSql;

namespace Haly.IntegrationTests.Fixtures;

public class HalyApiFactory : WebApplicationFactory<IApiMarker>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16")
        .Build();

    private DbConnection _dbConnection = default!;
    private Respawner _respawner = default!;

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        await ApplyMigrations();
        await InitializeRespawner();
    }

    public new Task DisposeAsync() => _dbContainer.DisposeAsync().AsTask();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:LibraryConnection", _dbContainer.GetConnectionString());

        // Disable sentry integration for tests.
        builder.UseSentry(options => { options.Dsn = ""; });
    }

    public Task ResetDatabase()
    {
        return _respawner.ResetAsync(_dbConnection);
    }

    private async Task ApplyMigrations()
    {
        using var scope = Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
        await context.Database.MigrateAsync();
    }

    private async Task InitializeRespawner()
    {
        _dbConnection = new NpgsqlConnection(_dbContainer.GetConnectionString());
        await _dbConnection.OpenAsync();

        _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"],
        });
    }
}
