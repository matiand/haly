using Haly.WebApp;
using Haly.WebApp.Data;
using Haly.WebApp.Features.CurrentUser.TokenManagement;
using Haly.WebApp.Models;
using Haly.WebApp.ThirdPartyApis.Genius;
using Haly.WebApp.ThirdPartyApis.Spotify;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace Haly.IntegrationTests.Fixtures;

public static class WebApplicationFactoryExtensions
{
    public static WebApplicationFactory<IApiMarker> AuthenticateWith(this WebApplicationFactory<IApiMarker> factory,
        PrivateUser me)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                var mock = Substitute.For<ICurrentUserStore>();
                mock.Token.Returns("foo");
                mock.User.Returns(me);

                services.RemoveAll<ICurrentUserStore>();
                services.AddSingleton<ICurrentUserStore>(_ => mock);
            });
        });
    }

    public static WebApplicationFactory<IApiMarker> MockSpotifyService(this WebApplicationFactory<IApiMarker> factory,
        Action<ISpotifyService> configureMock)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                var mock = Substitute.For<ISpotifyService>();
                configureMock(mock);

                services.RemoveAll<ISpotifyService>();
                services.AddTransient<ISpotifyService>(_ => mock);
            });
        });
    }

    public static WebApplicationFactory<IApiMarker> MockSpotifyPlaybackService(this WebApplicationFactory<IApiMarker> factory,
        Action<ISpotifyPlaybackService> configureMock)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                var mock = Substitute.For<ISpotifyPlaybackService>();
                configureMock(mock);

                services.RemoveAll<ISpotifyPlaybackService>();
                services.AddTransient<ISpotifyPlaybackService>(_ => mock);
            });
        });
    }

    public static WebApplicationFactory<IApiMarker> SeedDatabase(this WebApplicationFactory<IApiMarker> factory,
        Action<LibraryContext> addEntities)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();

        addEntities(db);
        db.SaveChanges();

        return factory;
    }

    public static WebApplicationFactory<IApiMarker> MockGeniusApi(this WebApplicationFactory<IApiMarker> factory,
        Action<IGeniusApi> configureMock)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                var mock = Substitute.For<IGeniusApi>();
                configureMock(mock);

                services.RemoveAll<IGeniusApi>();
                services.AddTransient<IGeniusApi>(_ => mock);
            });
        });
    }
}
