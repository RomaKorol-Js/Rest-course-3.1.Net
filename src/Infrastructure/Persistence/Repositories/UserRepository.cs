using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using LanguageExt;

namespace Infrastructure.Persistence.Repositories;

public class UserRepository(ApplicationDbContext context) :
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
}