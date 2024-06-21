using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.ErrorHandling;

namespace Haly.IntegrationTests.Controllers.PlayerController;

public class SetRepeatModeTests(HalyApiWithoutDbFactory apiFactory) : IClassFixture<HalyApiWithoutDbFactory>
{
    [Fact]
    public async Task Endpoint_Returns400BadRequest_WhenRepeatModeParamIsInvalid()
    {
        var client = apiFactory
            .AuthenticateWith(TestDataBuilder.Me.Generate())
            .CreateClient();

        var badResponse = await client.PutAsync("/Me/Player/repeat-mode?repeatMode=foo", null!);
        var problem = await badResponse.Content.ReadFromJsonAsync<ValidationProblem>();

        badResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problem!.Errors.First().Should().Be("RepeatMode must be one of: 'off', 'context', 'track'");
    }
}
