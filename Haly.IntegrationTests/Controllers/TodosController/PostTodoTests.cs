using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Haly.IntegrationTests.Fixtures;
using Haly.WebApp.Features.ErrorHandling;
using Haly.WebApp.Models.Todos;

namespace Haly.IntegrationTests.Controllers.TodosController;

[Collection("Shared Database Tests")]
public class PostTodoTests(HalyApiFactory apiFactory) : IAsyncLifetime
{
    public Task InitializeAsync() => Task.CompletedTask;

    // [Fact]
    // public async Task Endpoint_Returns400BadRequest_WhenRequestIsInvalid()
    // {
    //     // Arrange
    //     var client = apiFactory.CreateClient();
    //
    //     // Act
    //     var wrongType = await client.PostAsJsonAsync("/Todos",
    //         new CreateTodoRequestBody { PlaybackUri = "Foo", Type = (TodoType)9000 });
    //     var emptyPlaybackUri = await client.PostAsJsonAsync("/Todos",
    //         new CreateTodoRequestBody { PlaybackUri = "", Type = TodoType.Playlist });
    //     var noPlaybackUri =
    //         await client.PostAsJsonAsync("/Todos", new CreateTodoRequestBody { Type = TodoType.Playlist });
    //
    //     // Assert
    //     wrongType.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    //     (await wrongType.Content.ReadFromJsonAsync<ValidationProblem>())!
    //         .Errors.First()
    //         .Should()
    //         .Contain("Type");
    //
    //     emptyPlaybackUri.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    //     (await emptyPlaybackUri.Content.ReadFromJsonAsync<ValidationProblem>())!
    //         .Errors.First()
    //         .Should()
    //         .Contain("Playback Uri");
    //
    //     // This one is caught by ASP.NET, there is no validation problem.
    //     noPlaybackUri.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    // }

    [Fact]
    public async Task Endpoint_ByKey()
    {
        // Arrange
        var client = apiFactory.CreateClient();
        var key = "mali";

        // Act
        var resp = await client.GetAsync($"/Todos/key={key}");
        var dto = await resp.Content.ReadFromJsonAsync<TodoIddTo>();

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        dto!.Id.Should().Be(key);

    }

    public Task DisposeAsync() => apiFactory.ResetDatabase();
}

public record TodoIddTo
{
    public string Id { get; set; }
}
