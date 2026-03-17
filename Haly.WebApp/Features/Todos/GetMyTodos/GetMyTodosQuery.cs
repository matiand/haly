using Haly.WebApp.Data;
using Haly.WebApp.Models.Todos;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Haly.WebApp.Features.Todos.GetMyTodos;

public record GetMyTodosQuery(string UserId, string? UriFilter, bool OnlyActive) : IRequest<BacklogDto>;

public class GetMyTodosQueryHandler(LibraryContext db) : IRequestHandler<GetMyTodosQuery, BacklogDto>
{
    public async Task<BacklogDto> Handle(GetMyTodosQuery request, CancellationToken cancellationToken)
    {
        IQueryable<Todo> todosQueryable;

        if (string.IsNullOrEmpty(request.UriFilter))
        {
            // We have to use FromSql because 'Uri' is our custom type.
            todosQueryable = db.Todos.FromSql(
                $"""SELECT * FROM "Todos" WHERE "UserId" = {request.UserId}""");
        }
        else
        {
            todosQueryable = db.Todos
                .Where(t => t.UserId == request.UserId && EF.Functions.ILike(t.Uri, $"%{request.UriFilter}%"));
        }

        var todos = await todosQueryable.ToListAsync(cancellationToken);
        var tracks = todos.Where(t => t.Uri.IsTrack);

        return new BacklogDto
        {
            All = todos.Adapt<List<TodoDto>>(),
            AlbumsAndPlaylists = [],
            Tracks = tracks.Adapt<List<TodoDto>>()
        };
    }
}
