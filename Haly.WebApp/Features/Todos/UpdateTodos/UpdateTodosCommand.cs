using Haly.WebApp.Data;
using Haly.WebApp.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Haly.WebApp.Features.Todos.UpdateTodos;

// todo: add validation
// Command must implement IRequest<Unit>, otherwise our ValidationBehavior for it won't work.
public record UpdateTodosCommand(PrivateUser User, UpdateTodosRequestBody Body, bool Completed) : IRequest<Unit>;

public class UpdateTodosCommandHandler(LibraryContext db) : IRequestHandler<UpdateTodosCommand, Unit>
{
    public async Task<Unit> Handle(UpdateTodosCommand request, CancellationToken cancellationToken)
    {
        var todos = await db.Todos.Where(t => t.UserId == request.User.Id && request.Body.Uris.Contains(t.Uri))
            .ToListAsync(cancellationToken);

        foreach (var todo in todos)
        {
            todo.CompletedAt = request.Completed ? DateTimeOffset.Now : null;
        }

        return Unit.Value;
    }
}
