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
public class CollectNewReleasesTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    private HttpClient _client;
    private NewReleasesJobDto? _job;

    private readonly List<ArtistCard> _followedArtists =
        TestDataBuilder.Artist.Generate(count: 3).Adapt<List<ArtistCard>>();

    public async Task InitializeAsync()
    {
        var currentUser = TestDataBuilder.Me.Generate();

        _client = apiFactory
            .AuthenticateWith(currentUser)
            .SeedDatabase(db => db.Users.Add(currentUser))
            .MockSpotifyService(spotify =>
            {
                spotify.GetCurrentUserFollows().Returns(_followedArtists);

                foreach (var artist in _followedArtists)
                {
                    spotify.GetArtistReleases(artist.Id, ArtistRelease.Album, Arg.Any<string>())
                        .Returns(TestDataBuilder.ReleaseItem
                            .RuleFor(i => i.Type, _ => AlbumType.Album)
                            .RuleFor(i => i.Artists, _ => [artist.Adapt<ArtistBrief>()])
                            .RuleFor(i => i.ReleaseDate,
                                f => f.Random.Bool() ? f.Date.SoonDateOnly() : f.Date.PastDateOnly(yearsToGoBack: 1))
                            .Generate(count: 3));
                    spotify.GetArtistReleases(artist.Id, ArtistRelease.Singles, Arg.Any<string>())
                        .Returns(TestDataBuilder.ReleaseItem
                            .RuleFor(i => i.Type, _ => AlbumType.Ep)
                            .RuleFor(i => i.Artists, _ => [artist.Adapt<ArtistBrief>()])
                            .RuleFor(i => i.ReleaseDate,
                                f => f.Random.Bool() ? f.Date.SoonDateOnly() : f.Date.PastDateOnly(yearsToGoBack: 1))
                            .Generate(count: 3));
                }
            })
            .CreateClient();

        await _client.PostAsync("/Jobs/new-releases", null!);

        var jobResponse = await _client.GetAsync("/Jobs/new-releases/completed/latest");
        _job = await jobResponse.Content.ReadFromJsonAsync<NewReleasesJobDto>();
    }

    [Fact]
    public void Endpoint_CollectsNewReleases_FromArtistsFollowedByCurrentUser()
    {
        var collectedArtistIds = _job!.All.Select(i => i.Artists.First().Id).Distinct();

        collectedArtistIds.Should().BeEquivalentTo(_followedArtists.Select(i => i.Id));
    }

    [Fact]
    public void Endpoint_CollectsReleases_ThatAreNotOlderThan6Months()
    {
        var sixMonthsAgo = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(months: -6));

        _job!.All.Should().OnlyContain(i => i.ReleaseDate >= sixMonthsAgo);
    }

    public Task DisposeAsync()
    {
        return apiFactory.ResetDatabase();
    }
}
