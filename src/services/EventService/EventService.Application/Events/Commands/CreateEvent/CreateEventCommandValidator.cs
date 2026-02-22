using FluentValidation;

namespace EventService.Application.Events.Commands.CreateEvent;

public class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Location).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Zones).NotEmpty().WithMessage("At least one zone is required.");
        RuleForEach(x => x.Zones).ChildRules(zone =>
        {
            zone.RuleFor(z => z.Name).NotEmpty().MaximumLength(200);
            zone.RuleFor(z => z.Price).GreaterThanOrEqualTo(0);
            zone.RuleFor(z => z.Capacity).GreaterThan(0);
        });
    }
}
