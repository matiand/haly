using System.Globalization;
using Haly.WebApp.Data;
using Haly.WebApp.Models;
using Haly.WebApp.Models.Cards;
using Haly.WebApp.Models.Todos;
using Haly.WebApp.ThirdPartyApis.Spotify;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Haly.WebApp.Features.Todos.AddTodos;

// Command must implement IRequest<Unit>, otherwise our ValidationBehavior for it won't work.
public record AddTodosCommand(PrivateUser User, AddTodosRequestBody Body) : IRequest<Unit>;

public class AddTodosCommandHandler(LibraryContext db, ISpotifyService spotify) : IRequestHandler<AddTodosCommand, Unit>
{
    public async Task<Unit> Handle(AddTodosCommand request, CancellationToken cancellationToken)
    {
        var currentUserTodoUris = await db.Todos
            .Where(t => t.UserId == request.User.Id)
            .Select(t => t.Uri)
            .ToListAsync(cancellationToken);

        // Don't add duplicates.
        var urisToAdd = request.Body.Uris
            .Select(u => HalyUri.Parse(u, CultureInfo.InvariantCulture))
            .Where(u => !currentUserTodoUris.Contains(u))
            .ToList();

        var resources = await Task.WhenAll(urisToAdd.Select(uri => FetchTodoResource(uri, request.User.Market)));

        var todos = resources.Select((r, idx) => new Todo()
        {
            UserId = request.User.Id,
            Uri = urisToAdd[idx],
            Name = r.Name,
            ImageUrl = r.ImageUrl,
        });

        db.Todos.AddRange(todos);
        await db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<Card> FetchTodoResource(HalyUri uri, string userMarket)
    {
        if (uri.IsAlbum)
        {
            return (await spotify.GetAlbum(uri.Id, userMarket)).Adapt<Card>();
        }
        else if (uri.IsPlaylist)
        {
            return (await spotify.GetPlaylistWithTracks(uri.Id, userMarket)).Adapt<Card>();
        }
        else
        {
            return (await spotify.GetTracks([uri.Id], userMarket)).First();
        }
    }
}
