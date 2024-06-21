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

        ApplyMigrations();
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

    // It used to be an extension method, but when running 20+ tests, we would get this error:
    // More than twenty 'IServiceProvider' instances have been created for internal use by Entity Framework.
    // Rewriting it to an instance method fixes this issue.
    public WebApplicationFactory<IApiMarker> SeedDatabase(Action<LibraryContext> addEntities)
    {
        using var scope = Services.CreateScope();
        using var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();

        addEntities(db);
        db.SaveChanges();

        return this;
    }

    private void ApplyMigrations()
    {
        using var scope = Services.CreateScope();
        using var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();

        db.Database.Migrate();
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
