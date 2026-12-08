using Domain.Users;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IUserRepository
{
	Task<IReadOnlyList<User>> GetAll(CancellationToken cancellationToken);
	Task<Option<User?>> GetById(UserId id, CancellationToken cancellationToken);
	Task<Option<User?>> GetByName(string name, CancellationToken cancellationToken);
	Task<Option<User?>> GetByEmail(string email, CancellationToken cancellationToken);
	Task<User> Add(User user, CancellationToken cancellationToken);
	Task<User> Update(User user, CancellationToken cancellationToken);
	Task Delete(User user, CancellationToken cancellationToken);
    Task<UserProfilePicture> UploadProfilePictureForUser(UserProfilePicture profilePicture, Stream fileStream, CancellationToken cancellationToken);
}