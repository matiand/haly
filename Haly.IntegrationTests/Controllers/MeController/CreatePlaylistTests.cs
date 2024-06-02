using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Playlists;
using Mapster;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.MeController;

public class CreatePlaylistTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_Returns201Created_WhenPlaylistIsCreated()
    {
        // Arrange
        var newPlaylist = TestDataBuilder.Playlist.Generate();

        var httpClient = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .MockSpotifyService(spotify =>
            {
                spotify.CreatePlaylist(Arg.Any<string>(), Arg.Any<string>()).Returns(newPlaylist);
            })
            .CreateClient();

        // Act
        var response = await httpClient.PostAsync($"/Me/playlists?name={newPlaylist.Name}", null!);

        // Assert
        var createdPlaylist = await response.Content.ReadFromJsonAsync<PlaylistBriefDto>();
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location!.AbsolutePath.Should().Be($"/Playlists/{createdPlaylist!.Id}");
        createdPlaylist.Should().BeEquivalentTo(newPlaylist.Adapt<PlaylistBriefDto>());
    }
}
