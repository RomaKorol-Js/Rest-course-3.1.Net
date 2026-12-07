using Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CardImageConfiguration : IEntityTypeConfiguration<CardImage>
{
    public void Configure(EntityTypeBuilder<CardImage> builder)
    {
        builder.HasKey(image => image.Id);
        builder.Property(image => image.Id)
            .HasConversion(id => id.Value, value => new CardImageId(value));
        builder.Property(image => image.MainId)
            .HasConversion(id => id.Value, value => new CardId(value))
            .IsRequired();
        builder.Ignore(image => image.FilePath);
        builder.Property(image => image.FileName).HasColumnType("varchar(255)").IsRequired();
        builder.HasIndex(image => image.MainId).IsUnique();
        builder.HasOne(image => image.Main)
            .WithOne()
            .HasForeignKey<CardImage>(image => image.MainId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
