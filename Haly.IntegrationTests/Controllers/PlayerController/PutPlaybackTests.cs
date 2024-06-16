using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.GeneratedClients;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.ErrorHandling;
using Haly.WebApp.Features.Player.UpdatePlayback;
using Haly.WebApp.Models;
using Haly.WebApp.ThirdPartyApis.Spotify;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Haly.IntegrationTests.Controllers.PlayerController;

public class PutPlaybackTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_Returns404NotFound_WhenRequestedContentIsNotAvailable()
    {
        // Arrange
        var exception = new ApiException("",
            StatusCodes.Status502BadGateway,
            null!,
            new Dictionary<string, IEnumerable<string>>(),
            null!);

        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .MockSpotifyPlaybackService(spotify =>
            {
                spotify.UpdatePlayback(Arg.Any<string>(), Arg.Any<string?>()).Throws(exception);
            })
            .CreateClient();

        var requestBody = new UpdatePlaybackRequestBody()
        {
            ContextUri = "foo",
            WithImprovedShuffle = false,
        };

        // Act
        var response = await client.PutAsJsonAsync("/Me/Player/playback", requestBody);
        var problem = await response.Content.ReadFromJsonAsync<Problem>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        problem!.Title.Should().Be("Content is not available.");
    }

    [Fact]
    public async Task Endpoint_ReshufflesPlayback_WhenNewContextIsProvided_And_WithImprovedShuffleFlagIsOn()
    {
        // Arrange
        var album = TestDataBuilder.ReleaseItem.Generate();
        ISpotifyPlaybackService spotifyMock = null!;

        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .MockSpotifyPlaybackService(spotify =>
            {
                spotifyMock = spotify;
                spotify.UpdatePlayback(Arg.Any<string>(), Arg.Any<string?>()).Returns(Task.CompletedTask);
                spotify.GetPlaybackState().Returns(new PlaybackState() { IsShuffled = true });
                spotify.ShufflePlayback(state: true).Returns(Task.CompletedTask);
            })
            .CreateClient();

        var requestBody = new UpdatePlaybackRequestBody()
        {
            ContextUri = album.Uri,
            WithImprovedShuffle = true,
        };

        // Act
        var response = await client.PutAsJsonAsync("/Me/Player/playback", requestBody);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Accepted);
        await spotifyMock.Received().ShufflePlayback(state: true);
    }

    [Fact]
    public async Task Endpoint_Returns400BadRequest_WhenRequestIsInvalid()
    {
        // Arrange
        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .CreateClient();

        // Act
        var noUrisResponse = await client.PutAsJsonAsync("/Me/Player/playback",
            new UpdatePlaybackRequestBody() { WithImprovedShuffle = false });
        var emptyContextUriResponse = await client.PutAsJsonAsync("/Me/Player/playback",
            new UpdatePlaybackRequestBody() { ContextUri = "", WithImprovedShuffle = false });
        var emptyTrackUriResponse = await client.PutAsJsonAsync("/Me/Player/playback",
            new UpdatePlaybackRequestBody() { TrackUri = "", WithImprovedShuffle = false });

        IEnumerable<HttpResponseMessage> responses = [noUrisResponse, emptyContextUriResponse, emptyTrackUriResponse];

        // Assert
        noUrisResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        emptyContextUriResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        emptyTrackUriResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        foreach (var response in responses)
        {
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>();
            problem!.Errors.First().Should().Be("Either ContextUri or TrackUri must be provided.");
        }
    }
}
