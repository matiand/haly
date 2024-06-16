using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Playlists;
using Haly.WebApp.Features.Playlists.UpdatePlaylistDetails;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.PlaylistsController;

[Collection("Shared Database Tests")]
public class UpdatePlaylistDetailsTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_UpdatesPlaylistName()
    {
        // Arrange
        var playlist = TestDataBuilder.Playlist.Generate();

        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .SeedDatabase(db => db.Playlists.Add(playlist))
            .MockSpotifyService(spotify =>
                spotify.UpdatePlaylistDetails(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
                    .Returns(Task.CompletedTask))
            .CreateClient();

        var requestBody = new UpdatePlaylistDetailsRequestBody("foo", playlist.Description!);

        // Act
        var response = await client.PutAsJsonAsync($"/Playlists/{playlist.Id}/details", requestBody);
        var dto = await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlist.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        dto!.Name.Should().Be(requestBody.Name);
        dto.Description.Should().Be(requestBody.Description);
    }

    [Fact]
    public async Task Endpoint_UpdatesPlaylistDescription_WhenItIsNotEmpty()
    {
        // Arrange
        var playlist = TestDataBuilder.Playlist.Generate();

        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .SeedDatabase(db => db.Playlists.Add(playlist))
            .MockSpotifyService(spotify =>
                spotify.UpdatePlaylistDetails(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
                    .Returns(Task.CompletedTask))
            .CreateClient();

        var requestBody = new UpdatePlaylistDetailsRequestBody(playlist.Name, "");

        // Act
        var response = await client.PutAsJsonAsync($"/Playlists/{playlist.Id}/details", requestBody);
        var dto = await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlist.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        dto!.Name.Should().Be(requestBody.Name);
        dto.Description.Should().Be(playlist.Description);
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}
