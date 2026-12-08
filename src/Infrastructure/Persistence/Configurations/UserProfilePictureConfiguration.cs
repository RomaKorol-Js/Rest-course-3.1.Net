using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.Configuration;

public class UserProfilePictureConfiguration : IEntityTypeConfiguration<UserProfilePicture>
{
    public void Configure(EntityTypeBuilder<UserProfilePicture> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(id => id.Value, value => new UserProfilePictureId(value));
        builder.Property(x => x.MainId).HasConversion(id => id.Value, value => new UserId(value)).IsRequired();
        builder.Ignore(x => x.FilePath);
        builder.Property(x => x.FileName).HasColumnType("varchar(255)").IsRequired();
        builder.HasIndex(x => x.MainId).IsUnique();
        builder.HasOne(x => x.Main).WithOne().HasForeignKey<UserProfilePicture>(x => x.MainId).OnDelete(DeleteBehavior.Cascade);
    }
}