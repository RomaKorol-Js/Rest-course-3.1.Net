using System.Reflection;
using Domain.Cards;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext>options): DbContext(options)
{
    public DbSet<Card> Cards { get; init; }
    public DbSet<CardImage> CardImages { get; init; }
    public DbSet<UserProfilePicture> UserProfilePicture { get; init; }
    public DbSet<User> Users { get; init; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
