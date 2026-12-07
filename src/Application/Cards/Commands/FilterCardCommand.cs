using Application.Common.Interfaces.Repositories;
using Domain.Cards;
using MediatR;

namespace Application.Cards.Commands;

public record FilterCardCommand: IRequest<IReadOnlyList<Card>>
{
	public string? Name { get; init; }
	public string? Description { get; init; }
   public int? AttackFrom { get; init; }
	public int? AttackTo { get; init; }
	public int? HealthFrom { get; init; }
	public int? HealthTo { get; init; }
	public int? CostFrom { get; init; }
	public int? CostTo { get; init; }
	public CardDeckType? DeckType { get; init; }
}

public class FilterCardCommandHandler(ICardRepository cardRepository)
	: IRequestHandler<FilterCardCommand, IReadOnlyList<Card>>
{
    public Task<IReadOnlyList<Card>> Handle(FilterCardCommand reqest, CancellationToken cancellationToken)
	{
       return cardRepository.Filter(
			reqest.Name,
			reqest.Description,
			reqest.AttackFrom,
			reqest.AttackTo,
			reqest.HealthFrom,
			reqest.HealthTo,
			reqest.CostFrom,
			reqest.CostTo,
			reqest.DeckType,
			cancellationToken);
	}
}