using System.Net;
using System.Net.Http.Json;
using Bogus;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.IntegrationTests.Helpers;
using Haly.WebApp.Features.Lyrics.FindLyrics;
using Haly.WebApp.Features.Lyrics.UpdateGeniusLyrics;
using Haly.WebApp.ThirdPartyApis.Genius.Dtos;
using NSubstitute;

namespace Haly.IntegrationTests.Controllers.LyricsController;

[Collection("Shared Database Tests")]
public class PutLyricsTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoint_SearchesGeniusApi_ForLyricsThatHaveTheSameTitleAndPrimaryArtist()
    {
        // Arrange
        var trackName = new Faker().Commerce.ProductName();
        var searchResults = TestDataBuilder.GeniusApiResultItem
            .RuleFor(i => i.Title, trackName)
            .Generate(count: 2)
            .Select(result => new HitItemDto() { Result = result })
            .ToList();
        var requestBody = new GeniusQueryBody(trackName, searchResults.Last().Result.PrimaryArtist.Name, "");

        var client = apiFactory
            .MockGeniusApi(genius =>
            {
                genius.Search(Arg.Any<string>(), Arg.Any<string>())
                    .Returns(new ResponseDto<SearchResponseDto>()
                    { Response = new SearchResponseDto() { Hits = searchResults } });
            })
            .CreateClient();

        // Act
        var response = await client.PutAsJsonAsync("/Lyrics/foo", requestBody);
        var foundDto = await client.GetFromJsonAsync<LyricsDto>("/Lyrics/foo");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        foundDto!.GeniusUrl.Should().Be(searchResults.Last().Result.Url);
    }

    [Fact]
    public async Task Endpoint_SavesModelWithNoLyricsUrl_WhenNothingWasFoundInGeniusApi()
    {
        // Arrange
        var requestBody = new GeniusQueryBody(TrackName: "", ArtistName: "", GeniusToken: "");

        var client = apiFactory
            .MockGeniusApi(genius =>
            {
                genius.Search(Arg.Any<string>(), Arg.Any<string>())
                    .Returns(new ResponseDto<SearchResponseDto>() { Response = new SearchResponseDto() { Hits = [] } });
            })
            .CreateClient();

        // Act
        var response = await client.PutAsJsonAsync("/Lyrics/foo", requestBody);
        var foundDto = await client.GetFromJsonAsync<LyricsDto>("/Lyrics/foo");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        foundDto!.GeniusUrl.Should().BeNull();
    }

    [Fact]
    public async Task Endpoint_UpdatesLyricsUrl_WhenItIsChanged()
    {
        // Arrange
        var lyrics = TestDataBuilder.Lyrics.Generate();
        var trackName = new Faker().Commerce.ProductName();
        var searchResults = TestDataBuilder.GeniusApiResultItem
            .RuleFor(i => i.Title, trackName)
            .Generate(count: 2)
            .Select(result => new HitItemDto() { Result = result })
            .ToList();
        var requestBody = new GeniusQueryBody(trackName, searchResults.Last().Result.PrimaryArtist.Name, "");

        var client = apiFactory
            .SeedDatabase(db => db.LyricsSet.Add(lyrics))
            .MockGeniusApi(genius =>
            {
                genius.Search(Arg.Any<string>(), Arg.Any<string>())
                    .Returns(new ResponseDto<SearchResponseDto>()
                    { Response = new SearchResponseDto() { Hits = searchResults } });
            })
            .CreateClient();

        // Act
        var response = await client.PutAsJsonAsync($"/Lyrics/{lyrics.Id}", requestBody);
        var foundDto = await client.GetFromJsonAsync<LyricsDto>($"/Lyrics/{lyrics.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        foundDto!.GeniusUrl.Should().NotBe(lyrics.GeniusUrl);
        foundDto.GeniusUrl.Should().Be(searchResults.Last().Result.Url);
    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}
