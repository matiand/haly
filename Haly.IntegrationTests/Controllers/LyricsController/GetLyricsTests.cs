using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Lyrics.FindLyrics;
using Mapster;

namespace Haly.IntegrationTests.Controllers.LyricsController;

[Collection("Shared Database Tests")]
public class GetLyricsTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_Returns404NotFound_IfNotFound()
    {
        var client = apiFactory.CreateClient();

        var response = await client.GetAsync("/Lyrics/foo");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Endpoint_ReturnsLyricsDto_IfFound()
    {
        var lyrics = TestDataBuilder.Lyrics.Generate();

        var client = apiFactory
            .SeedDatabase(db => db.LyricsSet.Add(lyrics))
            .CreateClient();

        var response = await client.GetAsync($"/Lyrics/{lyrics.Id}");
        var dto = await response.Content.ReadFromJsonAsync<LyricsDto>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        dto.Should().BeEquivalentTo(lyrics.Adapt<LyricsDto>());
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}
