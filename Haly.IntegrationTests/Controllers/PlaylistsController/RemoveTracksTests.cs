using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Playlists.GetTracks;
using Haly.WebApp.Features.Playlists.RemoveTracks;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.PlaylistsController;

[Collection("Shared Database Tests")]
public class RemoveTracksTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_RemovesFirstMatchingTrack_WhenRequestBodyPositionInPlaylistIsMinusOne()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();

        var tracks = TestDataBuilder.PlaylistTrack.Generate(count: 6).ToList();
        tracks[index: 5].Id = tracks.First().Id;

        var playlist = TestDataBuilder.Playlist
            .RuleFor(p => p.Tracks, _ => tracks)
            .Generate();

        var client = apiFactory
            .SeedDatabase(db =>
            {
                db.Users.Add(me);
                db.Playlists.Add(playlist);
            })
            .AuthenticateWith(me)
            .MockSpotifyService(spotify => spotify.RemoveTracks("", []).ReturnsForAnyArgs(Task.CompletedTask))
            .CreateClient();

        // Act
        var request = new HttpRequestMessage()
        {
            Method = HttpMethod.Delete,
            RequestUri = new Uri($"/Playlists/{playlist.Id}/tracks"),
            Content = JsonContent.Create(new RemoveTracksRequestBody([
                new RemoveTrackDto()
                {
                    Uri = tracks.Last().Uri!,
                    Position = -1,
                },
            ])),
        };
        var response = await client.SendAsync(request);
        var paginatedTracksDto = await client.GetFromJsonAsync<PaginatedTracksDto>($"/Playlists/{playlist.Id}/tracks?limit=50");
        var updatedTracks = paginatedTracksDto!.Page.Items.ToList();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        updatedTracks.Count().Should().Be(tracks.Count - 1);
        updatedTracks.Last().Uri.Should().Be(tracks.Last().Uri);
    }

    [Fact]
    public async Task Endpoint_RemovesTrack_AccordingToRequestBodyPositionInPlaylist()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();

        var tracks = TestDataBuilder.PlaylistTrack.Generate(count: 6).ToList();
        tracks[index: 5].Id = tracks.First().Id;

        var playlist = TestDataBuilder.Playlist
            .RuleFor(p => p.Tracks, _ => tracks)
            .Generate();

        var client = apiFactory
             .SeedDatabase(db =>
             {
                 db.Users.Add(me);
                 db.Playlists.Add(playlist);
             })
             .AuthenticateWith(me)
             .MockSpotifyService(spotify => spotify.RemoveTracks("", []).ReturnsForAnyArgs(Task.CompletedTask))
             .CreateClient();

        // Act
        var request = new HttpRequestMessage()
        {
            Method = HttpMethod.Delete,
            RequestUri = new Uri($"/Playlists/{playlist.Id}/tracks"),
            Content = JsonContent.Create(new RemoveTracksRequestBody([
                new RemoveTrackDto()
                {
                    Uri = tracks.Last().Uri!,
                    Position = tracks.Count - 1,
                },
            ])),
        };
        var response = await client.SendAsync(request);
        var paginatedTracksDto = await client.GetFromJsonAsync<PaginatedTracksDto>($"/Playlists/{playlist.Id}/tracks?limit=50");
        var updatedTracks = paginatedTracksDto!.Page.Items.ToList();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        updatedTracks.Count().Should().Be(tracks.Count - 1);
        updatedTracks.Last().Uri.Should().Be(tracks.ElementAt(tracks.Count - 2).Uri);
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}
