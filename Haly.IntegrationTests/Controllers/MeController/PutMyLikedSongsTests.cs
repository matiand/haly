using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Playlists;
using Haly.WebApp.ThirdPartyApis.Spotify;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.MeController;

[Collection("Shared Database Tests")]
public class PutMyLikedSongsTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_CreatesLikedSongsPlaylist_IfItDoesNotExist()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();
        var likedSongsDto = new LikedSongsDto("foo", TestDataBuilder.PlaylistTrack.Generate(count: 10));

        var client = apiFactory
            .SeedDatabase(db => db.Users.Add(me))
            .AuthenticateWith(me)
            .MockSpotifyService(spotify =>
            {
                spotify.GetLikedSongsIfChanged(me.Market, prevSnapshotId: null).Returns(likedSongsDto);
            })
            .CreateClient();

        // Act
        var response = await client.PutAsync("/Me/tracks", null!);
        var playlist = await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{me.LikedSongsCollectionId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        playlist!.Name.Should().Be("Liked Songs");
        playlist.Owner.Name.Should().Be(me.Name);
        playlist.Tracks.Items.Select(t => t.Id).Should().BeEquivalentTo(likedSongsDto.Tracks.Select(t => t.Id));
    }

    [Fact]
    public async Task Endpoint_UpdatesLikedSongsPlaylist_IfItAlreadyExists()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();
        var likedSongsDtoOne = new LikedSongsDto("foo", TestDataBuilder.PlaylistTrack.Generate(count: 10));
        var likedSongsDtoTwo = new LikedSongsDto("bar", TestDataBuilder.PlaylistTrack.Generate(count: 20));

        var client = apiFactory
            .SeedDatabase(db => db.Users.Add(me))
            .AuthenticateWith(me)
            .MockSpotifyService(spotify =>
            {
                spotify.GetLikedSongsIfChanged(me.Market, prevSnapshotId: null).Returns(likedSongsDtoOne);
                spotify.GetLikedSongsIfChanged(me.Market, likedSongsDtoOne.SnapshotId).Returns(likedSongsDtoTwo);
            })
            .CreateClient();

        // Act
        await client.PutAsync("/Me/tracks", null!);
        var response = await client.PutAsync("/Me/tracks", null!);
        var playlist = await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{me.LikedSongsCollectionId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        playlist!.Name.Should().Be("Liked Songs");
        playlist.Owner.Name.Should().Be(me.Name);
        playlist.Tracks.Items.Select(t => t.Id).Should().BeEquivalentTo(likedSongsDtoTwo.Tracks.Select(t => t.Id));
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}
