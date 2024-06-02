using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Albums.GetAlbum;
using Mapster;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.AlbumsController;

public class GetAlbumTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_Returns200Ok()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();
        var album = TestDataBuilder.Album.Generate();

        var client = apiFactory
            .AuthenticateWith(me)
            .MockSpotifyService(spotify => { spotify.GetAlbum(album.Id, me.Market).Returns(album); })
            .CreateClient();

        // Act
        var response = await client.GetAsync($"/Albums/{album.Id}");
        var responseDto = await response.Content.ReadFromJsonAsync<AlbumDetailedDto>();
        var albumDto = album.Adapt<AlbumDetailedDto>();
        albumDto.TotalDuration = responseDto!.TotalDuration;

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        responseDto.Should().BeEquivalentTo(albumDto);
    }
}
