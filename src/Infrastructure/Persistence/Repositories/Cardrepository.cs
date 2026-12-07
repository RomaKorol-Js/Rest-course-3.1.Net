using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Storage;
using Domain.Cards;
using Microsoft.EntityFrameworkCore;
using LanguageExt;

namespace Infrastructure.Persistence.Repositories;

public class CardRepository(ApplicationDbContext context, IFileStorage fileStorage) :
ICardRepository, ICardQueries
{
    public async Task<IReadOnlyList<Card>> GetAll(CancellationToken
   cancellationToken)   
    {
        return await context.Cards.ToListAsync(cancellationToken);
    }
    public async Task<Option<Card?>> GetById(CardId id, CancellationToken
   cancellationToken)
    {
        var entity = await context.Cards.FirstOrDefaultAsync(x => x.Id == id,
cancellationToken);
        return entity ?? Option<Card>.None;
    }
    public async Task<Card> Add(Card card, CancellationToken
   cancellationToken)
    {
        await context.Cards.AddAsync(card, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return card;
    }

    public async Task<Option<Card?>> GetByName(string Name, CancellationToken cancellationToken)
    {
        var entity = await context.Cards.FirstOrDefaultAsync(x => x.Name == Name, cancellationToken);
        return entity ?? Option<Card>.None;
    }
    public async Task<Card> Update(Card card, CancellationToken cancellationToken)
    {
        context.Cards.Update(card);
        //await card.UpdateAsync(card, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return card;

    }
    public async Task Delete(Card card, CancellationToken cancellationToken)
    {
        context.Cards.Remove(card);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<CardImage> UploadImageForCard(CardImage image, Stream fileStream, CancellationToken cancellationToken)
    {
        var existingImage = await context.CardImages
            .FirstOrDefaultAsync(x => x.MainId == image.MainId, cancellationToken);

        if (existingImage is null)
        {
            await context.CardImages.AddAsync(image, cancellationToken);
        }
        else
        {
            existingImage.Rename(image.FileName);
            image = existingImage;
        }

        await context.SaveChangesAsync(cancellationToken);
        await fileStorage.SaveAsync(image.FileName, fileStream, cancellationToken);
        return image;
    }

    public async Task<IReadOnlyList<Card>> Filter(
        string? name,
        string? description,
        int? attackFrom,
        int? attackTo,
        int? healthFrom,
        int? healthTo,
        int? costFrom,
        int? costTo,
        CardDeckType? deckType,
        CancellationToken cancellationToken)
    {
        var query = context.Cards.AsQueryable();
        if (!string.IsNullOrEmpty(name))
        {
            var lowerName = name.ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(lowerName));
        }
        if (!string.IsNullOrEmpty(description))
        {
            var lowerDescription = description.ToLower();
            query = query.Where(c => c.Description.ToLower().Contains(lowerDescription));
        }
        if (attackFrom.HasValue)
            query = query.Where(c => c.Attack >= attackFrom.Value);
        if (attackTo.HasValue)
            query = query.Where(c => c.Attack <= attackTo.Value);
        if (healthFrom.HasValue)
            query = query.Where(c => c.Health >= healthFrom.Value);
        if (healthTo.HasValue)
            query = query.Where(c => c.Health <= healthTo.Value);
        if (costFrom.HasValue)
            query = query.Where(c => c.Cost >= costFrom.Value);
        if (costTo.HasValue)
            query = query.Where(c => c.Cost <= costTo.Value);
        if (deckType is not null)
            query = query.Where(c => c.CardDeckType == deckType);
        return await query.ToListAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<Card>> GetAllCardsWithoutImages(
        CancellationToken cancellationToken)
    {
        var cardIdsWithImage = await context.CardImages
            .AsNoTracking()
            .Select(x => x.MainId)

            .ToListAsync(cancellationToken);

        return await context.Cards
            .AsNoTracking()
            .Where(c => !cardIdsWithImage.Contains(c.Id))
            .ToListAsync(cancellationToken);
    }
}