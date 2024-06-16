using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using NSubstitute;
using ValidationProblem = Haly.WebApp.Features.ErrorHandling.ValidationProblem;

namespace Haly.IntegrationTests.Controllers.AlbumsController;

public class GetAlbumRecommendationsTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_Returns400BadRequest_WhenMoreThan5TrackIdsAreProvided()
    {
        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .MockSpotifyService(spotify => spotify.GetRecommendations("", "", "").ReturnsForAnyArgs([]))
            .CreateClient();
        var fiveIds = TestDataBuilder.AlbumTrack.Generate(count: 5).Select(t => t.Id);
        var sixIds = TestDataBuilder.AlbumTrack.Generate(count: 6).Select(t => t.Id);

        var goodResponse =
            await client.GetAsync($"/Albums/foo/recommendations?trackIds={string.Join(separator: ',', fiveIds)}");
        var badResponse =
            await client.GetAsync($"/Albums/foo/recommendations?trackIds={string.Join(separator: ',', sixIds)}");
        var badRequestProblem = await badResponse.Content.ReadFromJsonAsync<ValidationProblem>();

        goodResponse.IsSuccessStatusCode.Should().BeTrue();
        badResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        badRequestProblem!.Errors.First().Should().Be("Up to 5 track ids can be provided.");
    }

    [Fact]
    public async Task Endpoint_Returns400BadRequest_WhenNoTrackIdsAreProvided()
    {
        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .CreateClient();

        var badResponse = await client.GetAsync("/Albums/foo/recommendations?trackIds=");

        badResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
