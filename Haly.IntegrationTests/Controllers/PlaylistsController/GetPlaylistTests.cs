using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.ErrorHandling;
using Haly.WebApp.Features.Playlists;
using Haly.WebApp.Models;
using Mapster;

namespace Haly.IntegrationTests.Controllers.PlaylistsController;

[Collection("Shared Database Tests")]
public class GetPlaylistTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task OrdersTracksByPositionInPlaylistAscending_WhenNoSortOrderIsGiven()
    {
        // Arrange
        var playlist = TestDataBuilder.Playlist.Generate();
        playlist.Tracks = TestDataBuilder.PlaylistTrack.Generate(count: 10)
            .OrderByDescending(t => t.PositionInPlaylist)
            .ToList();

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.Add(playlist))
            .CreateClient();

        // Act
        var dto = await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlist.Id}");

        // Assert
        dto!.Tracks.Items.Select(t => t.PositionInPlaylist).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task OrdersTracksByNameInSpecifiedOrder_ThenByPositionInPlaylistAscending_WhenSortOrderIsTitle()
    {
        // Arrange
        var playlistOne = TestDataBuilder.Playlist.Generate();
        playlistOne.Tracks = TestDataBuilder.PlaylistTrack.Generate(count: 5);

        var playlistTwo = TestDataBuilder.Playlist.Generate();
        playlistTwo.Tracks = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.Name, _ => "Foo")
            .Generate(count: 3);

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.AddRange(playlistOne, playlistTwo))
            .CreateClient();

        // Act
        var dtoOne =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=title");
        var dtoOneDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=title_desc");

        var dtoTwo =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=title");
        var dtoTwoDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=title_desc");

        // Assert
        dtoOne!.Tracks.Items.Should().BeInAscendingOrder(t => t.Name);
        dtoOneDescending!.Tracks.Items.Should().BeInDescendingOrder(t => t.Name);

        // Yes, these 2 collections should be in the same order.
        dtoTwo!.Tracks.Items.Should().BeInAscendingOrder(t => t.PositionInPlaylist);
        dtoTwoDescending!.Tracks.Items.Should().BeInAscendingOrder(t => t.PositionInPlaylist);
    }

    [Fact]
    public async Task
        OrdersTracksByArtistNameInSpecifiedOrder_ThenByAlbumNameAscending_ThenByPositionInAlbumAscending_WhenSortOrderIsArtist()
    {
        // Arrange
        var playlistOne = TestDataBuilder.Playlist.Generate();
        playlistOne.Tracks = TestDataBuilder.PlaylistTrack.Generate(count: 5);

        var playlistTwo = TestDataBuilder.Playlist.Generate();
        var artist = TestDataBuilder.Artist.Generate();
        var album = TestDataBuilder.ReleaseItem.Generate();
        playlistTwo.Tracks = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.Artists, _ => [artist.Adapt<ArtistBrief>()])
            .RuleFor(t => t.Album, _ => album.Adapt<AlbumBrief>())
            .Generate(count: 3);

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.AddRange(playlistOne, playlistTwo))
            .CreateClient();

        // Act
        var dtoOne =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=artist");
        var dtoOneDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=artist_desc");

        var dtoTwo =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=artist");
        var dtoTwoDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=artist_desc");

        // Assert
        dtoOne!.Tracks.Items.Select(t => t.Artists.First().Name).Should().BeInAscendingOrder();
        dtoOneDescending!.Tracks.Items.Select(t => t.Artists.First().Name).Should().BeInDescendingOrder();

        // Yes, these 2 collections should be in the same order.
        dtoTwo!.TrackIds().Should().ContainInConsecutiveOrder(playlistTwo.TrackIds());
        dtoTwoDescending!.TrackIds().Should().ContainInConsecutiveOrder(playlistTwo.TrackIds());
    }

    [Fact]
    public async Task OrdersTracksByAlbumNameInSpecificOrder_ThenByPositionInAlbumAscending_WhenSortOrderIsAlbum()
    {
        // Arrange
        var playlistOne = TestDataBuilder.Playlist.Generate();
        playlistOne.Tracks = TestDataBuilder.PlaylistTrack.Generate(count: 5);

        var playlistTwo = TestDataBuilder.Playlist.Generate();
        var album = TestDataBuilder.ReleaseItem.Generate();
        playlistTwo.Tracks = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.Album, _ => album.Adapt<AlbumBrief>())
            .Generate(count: 3);

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.AddRange(playlistOne, playlistTwo))
            .CreateClient();

        // Act
        var dtoOne =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=album");
        var dtoOneDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=album_desc");

        var dtoTwo =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=album");
        var dtoTwoDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=album_desc");

        // Assert
        dtoOne!.Tracks.Items.Should().BeInAscendingOrder(t => t.Album.Name);
        dtoOneDescending!.Tracks.Items.Should().BeInDescendingOrder(t => t.Album.Name);

        dtoTwo!.TrackIds().Should().ContainInConsecutiveOrder(playlistTwo.TrackIds());
        dtoTwoDescending!.TrackIds().Should().ContainInConsecutiveOrder(playlistTwo.TrackIds());
    }

    [Fact]
    public async Task
        OrdersTracksByAddedAtDateInSpecifiedOrder_ThenByAlbumNameAscending_ThenByPositionInAlbumAscending_WhenSortOrderIsAddedAt()
    {
        // Arrange
        var playlistOne = TestDataBuilder.Playlist.Generate();
        playlistOne.Tracks = TestDataBuilder.PlaylistTrack.Generate(count: 5);

        var playlistTwo = TestDataBuilder.Playlist.Generate();
        var album = TestDataBuilder.ReleaseItem.Generate();
        playlistTwo.Tracks = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.Album, value: album.Adapt<AlbumBrief>())
            .RuleFor(t => t.AddedAt, value: DateTime.UtcNow)
            .Generate(count: 5);

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.AddRange(playlistOne, playlistTwo))
            .CreateClient();

        // Act
        var dtoOne =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=added_at");
        var dtoOneDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>(
                $"/Playlists/{playlistOne.Id}?sortOrder=added_at_desc");

        var dtoTwo =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=added_at");
        var dtoTwoDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>(
                $"/Playlists/{playlistTwo.Id}?sortOrder=added_at_desc");

        // Assert
        dtoOne!.Tracks.Items.Should().BeInAscendingOrder(t => t.AddedAt);
        dtoOneDescending!.Tracks.Items.Should().BeInDescendingOrder(t => t.AddedAt);

        dtoTwo!.TrackIds().Should().ContainInConsecutiveOrder(playlistTwo.TrackIds());
        dtoTwoDescending!.TrackIds().Should().ContainInConsecutiveOrder(playlistTwo.TrackIds());
    }

    [Fact]
    public async Task OrdersTracksByDurationInSpecifiedOrder_ThenByPositionInPlaylistAscending_WhenSortOrderIsDuration()
    {
        // Arrange
        var playlistOne = TestDataBuilder.Playlist.Generate();
        playlistOne.Tracks = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.DurationInMs, f => f.Random.Int(min: 10, max: 59))
            .Generate(count: 5);

        var playlistTwo = TestDataBuilder.Playlist.Generate();
        playlistTwo.Tracks = TestDataBuilder.PlaylistTrack
            .RuleFor(t => t.DurationInMs, value: 10000)
            .Generate(count: 5);

        var client = apiFactory
            .SeedDatabase(db => db.Playlists.AddRange(playlistOne, playlistTwo))
            .CreateClient();

        // Act
        var dtoOne =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistOne.Id}?sortOrder=duration");
        var dtoOneDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>(
                $"/Playlists/{playlistOne.Id}?sortOrder=duration_desc");

        var dtoTwo =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>($"/Playlists/{playlistTwo.Id}?sortOrder=duration");
        var dtoTwoDescending =
            await client.GetFromJsonAsync<PlaylistWithTracksDto>(
                $"/Playlists/{playlistTwo.Id}?sortOrder=duration_desc");

        // Assert
        dtoOne!.Tracks.Items.Should().BeInAscendingOrder(t => t.Duration);
        dtoOneDescending!.Tracks.Items.Should().BeInDescendingOrder(t => t.Duration);

        dtoTwo!.Tracks.Items.Should().BeInAscendingOrder(t => t.PositionInPlaylist);
        dtoTwoDescending!.Tracks.Items.Should().BeInAscendingOrder(t => t.PositionInPlaylist);
    }

    [Fact]
    public async Task Endpoint_Returns400BadRequest_WhenSortOrderIsInvalid()
    {
        // Arrange
        var client = apiFactory.CreateClient();

        // Act
        var response = await client.GetAsync($"/Playlists/foo?sortOrder=titles");
        var dto = await response.Content.ReadFromJsonAsync<ValidationProblem>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        dto!.Errors.First().Should().Contain("Sort Order");
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}

public static class PlaylistModelExtensions
{
    public static IEnumerable<string> TrackIds(this Playlist playlist) => playlist.Tracks.Select(t => t.Id!);

    public static IEnumerable<string> TrackIds(this PlaylistWithTracksDto playlist) =>
        playlist.Tracks.Items.Select(t => t.Id!);
}
