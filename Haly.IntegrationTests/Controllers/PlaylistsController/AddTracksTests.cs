using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.ErrorHandling;
using Haly.WebApp.Features.Playlists.AddTracks;
using Haly.WebApp.ThirdPartyApis.Spotify;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.PlaylistsController;

[Collection("Shared Database Tests")]
public class AddTracksTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_Returns409Confilict_WhenTracksAreAlreadyInPlaylist_And_StrategyIsFailWhenAnyDuplicate()
    {
        // Arrange
        var playlist = TestDataBuilder.Playlist
            .RuleFor(p => p.Tracks, _ => TestDataBuilder.PlaylistTrack.Generate(count: 10))
            .Generate();

        var newTracks = TestDataBuilder.PlaylistTrack.Generate(count: 5);
        var newTrackUris = newTracks.Select(t => t.Uri!)
            .Concat([playlist.Tracks.First().Uri!]);

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.Add(playlist))
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .CreateClient();

        // Act
        var response = await client.PostAsJsonAsync($"/Playlists/{playlist.Id}/tracks",
            new AddTracksRequestBody
            {
                TrackUris = newTrackUris,
                DuplicatesStrategy = DuplicatesStrategy.FailWhenAnyDuplicate,
            });
        var problem = await response.Content.ReadFromJsonAsync<DuplicateProblem>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        problem!.DuplicateType.Should().Be(DuplicateType.Some);
    }

    [Fact]
    public async Task Endpoint_AddsOnlyNewTracks_WhenStrategyIsAddNewOnes()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();
        var playlist = TestDataBuilder.Playlist
            .RuleFor(p => p.Tracks, _ => TestDataBuilder.PlaylistTrack.Generate(count: 10))
            .Generate();
        var newTracksUris = TestDataBuilder.PlaylistTrack.Generate(count: 5).Select(t => t.Uri!).ToList();

        var spotifyMock = Substitute.For<ISpotifyService>();
        var client = apiFactory
            .SeedDatabase(db =>
            {
                db.Users.Add(me);
                db.Playlists.Add(playlist);
            })
            .AuthenticateWith(me)
            .MockSpotifyService(spotify =>
            {
                spotify.AddTracks("", []).ReturnsForAnyArgs(Task.CompletedTask);
                spotifyMock = spotify;
            })
            .CreateClient();

        // Act
        var response = await client.PostAsJsonAsync($"/Playlists/{playlist.Id}/tracks",
            new AddTracksRequestBody
            {
                TrackUris = newTracksUris.Concat([playlist.Tracks.First().Uri!]),
                DuplicatesStrategy = DuplicatesStrategy.AddNewOnes,
            });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        await spotifyMock.Received()
            .AddTracks(playlist.Id, Arg.Is<IReadOnlyCollection<string>>(arg => arg.SequenceEqual(newTracksUris)));
    }

    [Fact]
    public async Task Endpoint_AddsAllTracks_WhenStrategyIsAddAll()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();
        var playlist = TestDataBuilder.Playlist
            .RuleFor(p => p.Tracks, _ => TestDataBuilder.PlaylistTrack.Generate(count: 10))
            .Generate();
        var tracksUris = TestDataBuilder.PlaylistTrack.Generate(count: 5)
            .Select(t => t.Uri!)
            .Concat([playlist.Tracks.First().Uri!])
            .ToList();

        var spotifyMock = Substitute.For<ISpotifyService>();
        var client = apiFactory
            .SeedDatabase(db =>
            {
                db.Users.Add(me);
                db.Playlists.Add(playlist);
            })
            .AuthenticateWith(me)
            .MockSpotifyService(spotify =>
            {
                spotify.AddTracks("", []).ReturnsForAnyArgs(Task.CompletedTask);
                spotifyMock = spotify;
            })
            .CreateClient();

        // Act
        var response = await client.PostAsJsonAsync($"/Playlists/{playlist.Id}/tracks",
            new AddTracksRequestBody
            {
                TrackUris = tracksUris,
                DuplicatesStrategy = DuplicatesStrategy.AddAll,
            });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        await spotifyMock.Received()
            .AddTracks(playlist.Id, Arg.Is<IReadOnlyCollection<string>>(arg => arg.SequenceEqual(tracksUris)));
    }

    [Fact]
    public async Task Endpoint_Returns400BadRequest_WhenRequestIsInvalid()
    {
        // Arrange
        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .CreateClient();
        var album = TestDataBuilder.ReleaseItem.Generate();

        // Act
        var badDuplicatesStrategyResponse = await client.PostAsJsonAsync("/Playlists/foo/tracks",
            new AddTracksRequestBody
            {
                CollectionUri = album.Uri,
                DuplicatesStrategy = (DuplicatesStrategy)9000,
            });
        var badDuplicatesStrategyProblem =
            await badDuplicatesStrategyResponse.Content.ReadFromJsonAsync<ValidationProblem>();

        var emptyContextUriResponse = await client.PostAsJsonAsync("/Playlists/foo/tracks", new AddTracksRequestBody
        {
            CollectionUri = "",
        });
        var emptyTrackUrisResponse = await client.PostAsJsonAsync("/Playlists/foo/tracks", new AddTracksRequestBody
        {
            TrackUris = ["", ""],
        });
        var noUrisResponse = await client.PostAsJsonAsync("/Playlists/foo/tracks", new AddTracksRequestBody());
        List<HttpResponseMessage> uriResponses = [emptyContextUriResponse, emptyTrackUrisResponse, noUrisResponse];

        // Assert
        badDuplicatesStrategyResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        badDuplicatesStrategyProblem!.Errors.First().Should().Contain("Duplicates Strategy");

        foreach (var response in uriResponses)
        {
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>();
            problem!.Errors.First().Should().Be("Either CollectionUri or TrackUris must be provided.");
        }
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}
