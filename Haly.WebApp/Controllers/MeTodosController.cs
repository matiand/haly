using DotSwashbuckle.AspNetCore.Annotations;
using Haly.WebApp.Features.CurrentUser.TokenManagement;
using Haly.WebApp.Features.Todos.AddTodos;
using Haly.WebApp.Features.Todos.GetMyTodos;
using Haly.WebApp.Features.Todos.RemoveTodos;
using Haly.WebApp.Features.Todos.UpdateTodos;
using Haly.WebApp.Models.Tracks;
using Haly.WebApp.ThirdPartyApis.Spotify;
using Microsoft.AspNetCore.Mvc;

namespace Haly.WebApp.Controllers;

[Route("Me/Todos")]
public class MeTodosController : ApiControllerBase
{
    [HttpGet("")]
    [SwaggerOperation(Summary = "Get current user's todo items")]
    [SwaggerResponse(statusCode: 200, "Current user's 'Backlog'", typeof(BacklogDto))]
    public async Task<BacklogDto> GetMyTodos([FromQuery] string? uriFilter, [FromQuery] bool onlyActive, ICurrentUserStore meStore)
    {
        var userId = meStore.User!.Id;
        var backlog = await Mediator.Send(new GetMyTodosQuery(userId, uriFilter, onlyActive));

        return backlog;
    }

    [HttpPut("")]
    [SwaggerOperation(Summary = "Save todo items to your 'Backlog'")]
    [SwaggerResponse(statusCode: 204, "Saved")]
    [CallsSpotifyApi(SpotifyScopes.PlaylistReadPrivate)]
    public async Task<ActionResult> SaveMyTodos(AddTodosRequestBody body, ICurrentUserStore meStore)
    {
        var user = meStore.User!;
        await Mediator.Send(new AddTodosCommand(user, body));

        return NoContent();
    }

    [HttpDelete("")]
    [SwaggerOperation(Summary = "Remove todo items from your 'Backlog'")]
    [SwaggerResponse(statusCode: 204, "Deleted")]
    public async Task<ActionResult> DeleteMyTodos(RemoveTodosRequestBody body, ICurrentUserStore meStore)
    {
        var user = meStore.User!;
        await Mediator.Send(new RemoveTodosCommand(user, body));

        return NoContent();
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get todo's tracks")]
    [SwaggerResponse(statusCode: 200, "Page of tracks", typeof(IEnumerable<Track>))]
    public async Task<IEnumerable<Track>> GetTracks(string id)
    {
        return [];
    }


    [HttpPut("/completed")]
    [SwaggerOperation(Summary = "Mark todos as completed")]
    [SwaggerResponse(statusCode: 204, "Marked successfully")]
    public async Task<ActionResult> MarkAsCompleted(UpdateTodosRequestBody body, ICurrentUserStore meStore)
    {
        var user = meStore.User!;
        await Mediator.Send(new UpdateTodosCommand(user, body, Completed: true));

        return NoContent();
    }

    [HttpDelete("/completed")]
    [SwaggerOperation(Summary = "Unmark todos as completed")]
    [SwaggerResponse(statusCode: 204, "Unmarked successfully")]
    public async Task<ActionResult> UnmarkAsCompleted(UpdateTodosRequestBody body, ICurrentUserStore meStore)
    {
        var user = meStore.User!;
        await Mediator.Send(new UpdateTodosCommand(user, body, Completed: false));

        return NoContent();
    }
}
