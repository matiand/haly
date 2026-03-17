using FluentValidation;

namespace Haly.WebApp.Features.Todos.AddTodos;

public class AddTodosCommandValidator : AbstractValidator<AddTodosCommand>
{
    public AddTodosCommandValidator()
    {
        // RuleFor(x => x.Body.Type).IsInEnum();
        RuleFor(x => x.Body.Uris)
            .NotEmpty();

        // todo: delete this
        // {
        //     Enum.TryParse(value, ignoreCase: true, out TodoItemType type);
        //    // return parsedValue is not null;
        // });
    }
}
