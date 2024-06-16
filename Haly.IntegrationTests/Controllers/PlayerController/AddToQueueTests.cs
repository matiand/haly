using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.ErrorHandling;
using Haly.WebApp.Features.Player.AddToQueue;

namespace Haly.IntegrationTests.Controllers.PlayerController;

public class AddToQueueTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_Returns400BadRequest_OnMissingUris()
    {
        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .CreateClient();

        var requestWithNoUris = await client.PostAsJsonAsync("/Me/Player/queue", new AddToQueueRequestBody());
        var requestWithEmptyUris = await client.PostAsJsonAsync("/Me/Player/queue",
            new AddToQueueRequestBody { CollectionUri = "", TrackUris = ["", ""] });
        var noUrisProblem = await requestWithNoUris.Content.ReadFromJsonAsync<ValidationProblem>();
        var emptyUrisProblem = await requestWithEmptyUris.Content.ReadFromJsonAsync<ValidationProblem>();

        requestWithNoUris.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        noUrisProblem!.Errors.First().Should().Be("Either CollectionUri or TrackUris must be provided.");
        requestWithEmptyUris.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        emptyUrisProblem!.Errors.First().Should().Be("Either CollectionUri or TrackUris must be provided.");
    }
}
