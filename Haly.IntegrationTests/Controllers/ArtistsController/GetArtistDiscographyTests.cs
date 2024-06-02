using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Artists.GetDiscography;
using Haly.WebApp.Models;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.ArtistsController;

public class GetArtistDiscographyTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_ReturnsArtistReleases_GroupedByReleaseType()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();
        var artist = TestDataBuilder.Artist.Generate();

        var client = apiFactory
            .AuthenticateWith(me)
            .MockSpotifyService(spotify =>
            {
                spotify.GetArtistReleases(artist.Id, ArtistRelease.Album, me.Market)
                    .Returns(TestDataBuilder.ReleaseItem.RuleFor(x => x.Type, AlbumType.Album).Generate(count: 5));

                spotify.GetArtistReleases(artist.Id, ArtistRelease.Singles, me.Market)
                    .Returns(TestDataBuilder.ReleaseItem.RuleFor(x => x.Type, AlbumType.OneSong).Generate(count: 5));

                spotify.GetArtistReleases(artist.Id, ArtistRelease.Compilation, me.Market)
                    .Returns(TestDataBuilder.ReleaseItem.RuleFor(x => x.Type, AlbumType.Compilation)
                        .Generate(count: 5));
            })
            .CreateClient();

        // Act
        var dto = await client.GetFromJsonAsync<ArtistDiscographyDto>($"/Artists/{artist.Id}/discography");

        // Assert
        dto!.All.Should().HaveCount(expected: 15);

        dto.Albums.Should().HaveCount(expected: 5);
        dto.Albums.Should().AllSatisfy(x => x.Type.Should().Be(AlbumType.Album));

        dto.SinglesAndEps.Should().HaveCount(expected: 5);
        dto.SinglesAndEps.Should().AllSatisfy(x => x.Type.Should().Be(AlbumType.OneSong));

        dto.Compilations.Should().HaveCount(expected: 5);
        dto.Compilations.Should().AllSatisfy(x => x.Type.Should().Be(AlbumType.Compilation));
    }

    [Fact]
    public async Task Endpoint_ReturnsArtistReleases_OrderedByReleaseDate_NewestFirst()
    {
        // Arrange
        var me = TestDataBuilder.Me.Generate();
        var artist = TestDataBuilder.Artist.Generate();

        var client = apiFactory
            .AuthenticateWith(me)
            .MockSpotifyService(spotify =>
            {
                spotify.GetArtistReleases(artist.Id, ArtistRelease.Album, me.Market)
                    .Returns(TestDataBuilder.ReleaseItem.RuleFor(x => x.Type, AlbumType.Album).Generate(count: 5));

                spotify.GetArtistReleases(artist.Id, ArtistRelease.Singles, me.Market)
                    .Returns(TestDataBuilder.ReleaseItem.RuleFor(x => x.Type, AlbumType.OneSong).Generate(count: 5));

                spotify.GetArtistReleases(artist.Id, ArtistRelease.Compilation, me.Market)
                    .Returns(TestDataBuilder.ReleaseItem.RuleFor(x => x.Type, AlbumType.Compilation)
                        .Generate(count: 5));
            })
            .CreateClient();

        // Act
        var dto = await client.GetFromJsonAsync<ArtistDiscographyDto>($"/Artists/{artist.Id}/discography");

        // Assert
        dto!.All.Should().BeInDescendingOrder(x => x.ReleaseDate);
        dto.Albums.Should().BeInDescendingOrder(x => x.ReleaseDate);
        dto.SinglesAndEps.Should().BeInDescendingOrder(x => x.ReleaseDate);
        dto.Compilations.Should().BeInDescendingOrder(x => x.ReleaseDate);
    }
}
