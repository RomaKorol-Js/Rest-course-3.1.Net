using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Storage;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using LanguageExt;

namespace Infrastructure.Persistence.Repositories;

public class UserRepository(ApplicationDbContext context, IFileStorage fileStorage) :
IUserRepository, IUserQueries
{
	public async Task<IReadOnlyList<User>> GetAll(CancellationToken cancellationToken)
	{
		return await context.Users.ToListAsync(cancellationToken);
	}
	public async Task<Option<User?>> GetById(UserId id, CancellationToken cancellationToken)
	{
		var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
		return user;
	}
	public async Task<Option<User?>> GetByName(string name, CancellationToken cancellationToken)
	{
		var user = await context.Users.FirstOrDefaultAsync(u => u.Name == name, cancellationToken);
		return user;
	}
	public async Task<Option<User?>> GetByEmail(string email, CancellationToken cancellationToken)
	{
		var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
		return user;
	}
	public async Task<User> Add(User user, CancellationToken cancellationToken)
	{
		context.Users.Add(user);
		await context.SaveChangesAsync(cancellationToken);
		return user;
	}
	public async Task<User> Update(User user, CancellationToken cancellationToken)
	{
		context.Users.Update(user);
		await context.SaveChangesAsync(cancellationToken);
		return user;
	}
	public async Task Delete(User user, CancellationToken cancellationToken)
	{
		context.Users.Remove(user);
		await context.SaveChangesAsync(cancellationToken);
	}
	public async Task<UserProfilePicture> UploadProfilePictureForUser(UserProfilePicture profilePicture, Stream fileStream, CancellationToken cancellationToken)
	{
		var existingProfilePicture = await context.UserProfilePicture.FirstOrDefaultAsync(x=>x.MainId == profilePicture.MainId, cancellationToken);
		if (existingProfilePicture == null) {
			await context.UserProfilePicture.AddAsync(profilePicture, cancellationToken);
		}
		else
		{
			existingProfilePicture.Rename(profilePicture.FileName);
			profilePicture = existingProfilePicture;
		}

		await context.SaveChangesAsync(cancellationToken);
		await fileStorage.SaveAsync(profilePicture.FileName, fileStream, cancellationToken);
		return profilePicture;
    }

	public async Task<IReadOnlyList<User>> GetAllWithProfilePirctures(CancellationToken cancellationToken)
	{
		var userIdsWithImage = await context.UserProfilePicture.AsNoTracking().Select(x => x.MainId).ToListAsync();

		return await context.Users.AsNoTracking().Where(x => userIdsWithImage.Contains(x.Id)).ToListAsync();
    }
}