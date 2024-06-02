using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Jobs.GetNewReleasesJob;
using Haly.WebApp.Models;
using Haly.WebApp.Models.Cards;
using Mapster;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.JobsController;

[Collection("Shared Database Tests")]
public class GetLatestCompletedNewReleasesJobTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_Returns404NotFound_WhenNothingWasFound()
    {
        var client = apiFactory.AuthenticateWith(TestDataBuilder.Me.Generate()).CreateClient();

        var response = await client.GetAsync("/Jobs/new-releases/completed/latest");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Endpoint_ReturnsLatestCompletedJob_WhenFound()
    {
        // Arrange
        var currentUser = TestDataBuilder.Me.Generate();
        var followedArtists = TestDataBuilder.Artist.Generate(count: 3).Adapt<List<ArtistCard>>();

        var client = apiFactory
            .AuthenticateWith(currentUser)
            .SeedDatabase(db => db.Users.Add(currentUser))
            .MockSpotifyService(spotify =>
            {
                spotify.GetCurrentUserFollows().Returns(followedArtists);

                foreach (var artist in followedArtists)
                {
                    spotify.GetArtistReleases(artist.Id, ArtistRelease.Album, Arg.Any<string>())
                        .Returns(TestDataBuilder.ReleaseItem
                            .RuleFor(i => i.Type, _ => AlbumType.Album)
                            .RuleFor(i => i.Artists, _ => [artist.Adapt<ArtistBrief>()])
                            .RuleFor(i => i.ReleaseDate, f => f.Date.SoonDateOnly())
                            .Generate(count: 3));
                    spotify.GetArtistReleases(artist.Id, ArtistRelease.Singles, Arg.Any<string>())
                        .Returns(TestDataBuilder.ReleaseItem
                            .RuleFor(i => i.Type, _ => AlbumType.Ep)
                            .RuleFor(i => i.Artists, _ => [artist.Adapt<ArtistBrief>()])
                            .RuleFor(i => i.ReleaseDate, f => f.Date.SoonDateOnly())
                            .Generate(count: 3));
                }
            })
            .CreateClient();

        // Act
        await client.PostAsync("/Jobs/new-releases", null!);
        var response = await client.GetAsync("/Jobs/new-releases/completed/latest");
        var job = await response.Content.ReadFromJsonAsync<NewReleasesJobDto>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        job!.FinishedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromHours(value: 1));
        job.SinglesAndEps.Should().HaveCount(3 * 3);
        job.Albums.Should().HaveCount(3 * 3);
    }

    public async Task DisposeAsync() => await apiFactory.ResetDatabase();
}
