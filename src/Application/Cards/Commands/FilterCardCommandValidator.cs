using FluentValidation;

namespace Application.Cards.Commands;

public class FilterCardCommandValidator : AbstractValidator<FilterCardCommand>
{
    public FilterCardCommandValidator()
    {
        RuleFor(x => x.Name).MaximumLength(64);
        RuleFor(x => x.Description).MaximumLength(248);
        RuleFor(x => x.AttackFrom).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AttackTo).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HealthFrom).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HealthTo).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CostFrom).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CostTo).GreaterThanOrEqualTo(0);

        RuleFor(x => x).Must(x =>
            !x.AttackFrom.HasValue || !x.AttackTo.HasValue || x.AttackFrom.Value <= x.AttackTo.Value)
            .WithMessage("AttackFrom must be less than or equal to AttackTo.");
        RuleFor(x => x).Must(x =>
            !x.HealthFrom.HasValue || !x.HealthTo.HasValue || x.HealthFrom.Value <= x.HealthTo.Value)
            .WithMessage("HealthFrom must be less than or equal to HealthTo.");
        RuleFor(x => x).Must(x =>
            !x.CostFrom.HasValue || !x.CostTo.HasValue || x.CostFrom.Value <= x.CostTo.Value)
            .WithMessage("CostFrom must be less than or equal to CostTo.");
    }
}