using Haly.WebApp.Data;
using Haly.WebApp.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Haly.WebApp.Features.Todos.RemoveTodos;

// todo: add validation
// Command must implement IRequest<Unit>, otherwise our ValidationBehavior for it won't work.
public record RemoveTodosCommand(PrivateUser User, RemoveTodosRequestBody Body) : IRequest<Unit>;

public class DeleteTodoCommandHandler(LibraryContext db) : IRequestHandler<RemoveTodosCommand, Unit>
{
    public async Task<Unit> Handle(RemoveTodosCommand request, CancellationToken cancellationToken)
    {
        await db.Todos
            .Where(t => t.UserId == request.User.Id && request.Body.Uris.Contains(t.Uri))
            .ExecuteDeleteAsync(cancellationToken);

        return Unit.Value;
    }
}
