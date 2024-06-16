using FluentValidation;

namespace Haly.WebApp.Features.Player.UpdatePlayback;

public class UpdatePlaybackCommandValidator : AbstractValidator<UpdatePlaybackCommand>
{
    public UpdatePlaybackCommandValidator()
    {
        RuleFor(command => command.Body.ContextUri)
            .NotEmpty()
            .When(command => string.IsNullOrWhiteSpace(command.Body.TrackUri))
            .WithMessage("Either ContextUri or TrackUri must be provided.");

        RuleFor(command => command.Body.TrackUri)
            .NotEmpty()
            .When(command => string.IsNullOrWhiteSpace(command.Body.ContextUri))
            .WithMessage("Either ContextUri or TrackUri must be provided.");
    }
}
