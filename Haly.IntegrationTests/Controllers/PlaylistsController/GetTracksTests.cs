using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.ErrorHandling;
using Haly.WebApp.Features.Playlists.GetTracks;
using Haly.WebApp.Models;
using Mapster;

namespace Haly.IntegrationTests.Controllers.PlaylistsController;

[Collection("Shared Database Tests")]
public class GetTracksTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_Returns400BadRequest_WhenRequestIsInvalid()
    {
        // Arrange
        var client = apiFactory.CreateClient();

        // Act
        var responseOne =
            await client.GetAsync("/Playlists/foo/tracks?limit=0&offset=-20&sortOrder=titles&searchTerm=\\");
        var responseTwo = await client.GetAsync("/Playlists/foo/tracks");
        var responseThree = await client.GetAsync("/Playlists/foo/tracks?limit=201&offset=9000");
        var problemOne = await responseOne.Content.ReadFromJsonAsync<ValidationProblem>();
        var problemTwo = await responseTwo.Content.ReadFromJsonAsync<ValidationProblem>();
        var problemThree = await responseThree.Content.ReadFromJsonAsync<ValidationProblem>();

        // Assert
        responseOne.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problemOne!.Errors.Should().ContainMatch("*Limit*");
        problemOne.Errors.Should().ContainMatch("*Offset*");
        problemOne.Errors.Should().ContainMatch("*Sort Order*");
        problemOne.Errors.Should().Contain("SearchTerm must be a valid regular expression");

        responseTwo.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problemTwo!.Errors.Should().ContainMatch("*Limit*");

        responseThree.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problemThree!.Errors.First().Should().Contain("Limit");
    }

    [Fact]
    public async Task OrdersTracksByPositionInPlaylist_WhenNoSortOrderIsSpecified()
    {
        // Arrange
        var playlist = TestDataBuilder.Playlist.Generate();
        playlist.Tracks = TestDataBuilder.PlaylistTrack.Generate(count: 50)
            .OrderByDescending(t => t.PositionInPlaylist)
            .ToList();

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.Add(playlist))
            .CreateClient();

        // Act
        var dto = await client.GetFromJsonAsync<PaginatedTracksDto>($"/Playlists/{playlist.Id}/tracks?limit=100");

        // Assert
        dto!.TotalDuration.Should().NotBe("");
        dto.Page.Limit.Should().Be(expected: 100);
        dto.Page.Offset.Should().Be(expected: 0);
        dto.Page.Total.Should().Be(expected: 50);
        dto.Page.Items.Should().BeInAscendingOrder(t => t.PositionInPlaylist);
    }

    [Fact]
    public async Task Endpoint_FiltersResultsBy_TrackName_AlbumName_ArtistName_WhenSearchTermIsSpecified()
    {
        // Arrange
        var trackOne = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.PositionInPlaylist, value: 0)
            .RuleFor(t => t.Name, value: "Track")
            .Generate();
        var trackTwo = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.PositionInPlaylist, value: 1)
            .RuleFor(t => t.Album,
                value: TestDataBuilder.ReleaseItem.RuleFor(a => a.Name, value: "Album").Generate().Adapt<AlbumBrief>())
            .Generate();
        var trackThree = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.PositionInPlaylist, value: 2)
            .RuleFor(t => t.Artists,
                value: [TestDataBuilder.Artist.RuleFor(a => a.Name, value: "Artist").Generate().Adapt<ArtistBrief>()])
            .Generate();
        var restOfTracks = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.PositionInPlaylist, f => f.IndexFaker + 3)
            .RuleFor(t => t.Name, value: "The Rest")
            .Generate(count: 10);

        var playlist = TestDataBuilder.Playlist
            .RuleFor(p => p.Tracks, _ => [trackOne, trackTwo, trackThree, .. restOfTracks])
            .Generate();

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.Add(playlist))
            .CreateClient();

        // Act
        var oneDto =
            await client.GetFromJsonAsync<PaginatedTracksDto>(
                $"/Playlists/{playlist.Id}/tracks?limit=50&offset=0&searchTerm=track");
        var twoDto =
            await client.GetFromJsonAsync<PaginatedTracksDto>(
                $"/Playlists/{playlist.Id}/tracks?limit=50&offset=0&searchTerm=album");
        var threeDto =
            await client.GetFromJsonAsync<PaginatedTracksDto>(
                $"/Playlists/{playlist.Id}/tracks?limit=50&offset=0&searchTerm=artist");
        var restDto =
            await client.GetFromJsonAsync<PaginatedTracksDto>(
                $"/Playlists/{playlist.Id}/tracks?limit=50&offset=0&searchTerm=the\\srest");

        // Assert
        oneDto!.Page.Total.Should().Be(expected: 1);
        oneDto.Page.Items.First().Id.Should().Be(trackOne.Id);

        twoDto!.Page.Total.Should().Be(expected: 1);
        twoDto.Page.Items.First().Id.Should().Be(trackTwo.Id);

        threeDto!.Page.Total.Should().Be(expected: 1);
        threeDto.Page.Items.First().Id.Should().Be(trackThree.Id);

        restDto!.Page.Total.Should().Be(restOfTracks.Count);
        restDto.Page.Items.Select(t => t.Id).Should().ContainInConsecutiveOrder(restOfTracks.Select(t => t.Id));
    }

    [Fact]
    public void Endpoint_Returns404NotFound_WhenPlaylistIsNotFound()
    {
        var client = apiFactory
            .CreateClient();

        var response = client.GetAsync("/Playlists/foo/tracks?limit=50&offset=0");

        response.Result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}
