
using Domain.Users;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IUserQueries
{
	Task<IReadOnlyList<User>> GetAll(CancellationToken cancellationToken);
	Task<Option<User?>> GetById(UserId id, CancellationToken cancellationToken);
	Task<Option<User?>> GetByName(string name, CancellationToken cancellationToken);
	Task<Option<User?>> GetByEmail(string email, CancellationToken cancellationToken);
	Task<IReadOnlyList<User>> GetAllWithProfilePirctures(CancellationToken cancellationToken);
}